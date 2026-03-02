using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;
using Nalashaa.WarehouseManagement.Domain.Exceptions;
using Nalashaa.WarehouseManagement.Domain.Repositories.Transactional;
using Nalashaa.WarehouseManagement.Infrastructure.Common;
using Nalashaa.WarehouseManagement.Service.Interfaces.InternalTransfer;

namespace Nalashaa.WarehouseManagement.Service.Services.InternalTransfer;

public class DispatchService : IDispatchService
{
    private readonly IInternalTransferRepository _transferRepo;
    private readonly IPickTaskRepository _pickRepo;
    private readonly IStockReservationRepository _reservationRepo;
    private readonly IDispatchRepository _dispatchRepo;
    private readonly IUnitOfWork _uow;

    public DispatchService(
        IInternalTransferRepository transferRepo,
        IPickTaskRepository pickRepo,
        IStockReservationRepository reservationRepo,
        IDispatchRepository dispatchRepo,
        IUnitOfWork uow)
    {
        _transferRepo = transferRepo;
        _pickRepo = pickRepo;
        _reservationRepo = reservationRepo;
        _dispatchRepo = dispatchRepo;
        _uow = uow;
    }

    public async Task<DispatchDetail?> GetByTransferOrderIdAsync(Guid transferOrderId)
        => await _dispatchRepo.GetByTransferOrderIdAsync(transferOrderId);

    public async Task<IEnumerable<DispatchNoteRow>> GetDispatchNoteAsync(Guid transferOrderId)
    {
        var rows = (await _dispatchRepo.GetDispatchNoteRowsAsync(transferOrderId)).ToList();
        if (!rows.Any())
            throw new InvalidOperationException(
                $"No dispatch note found for transfer order {transferOrderId}. " +
                "Ensure the order has been dispatched.");
        return rows;
    }

    public async Task<Guid> DispatchAsync(Guid transferOrderId)
    {
        var order = await _transferRepo.GetByIdAsync(transferOrderId)
            ?? throw new InvalidOperationException($"Transfer order {transferOrderId} not found.");

        if (order.Status == "Dispatched")
            throw new TransferBusinessException("Transfer order has already been dispatched.");

        if (order.Status != "PickGenerated" && order.Status != "PickCompleted")
            throw new TransferBusinessException(
                $"Transfer order must be in 'PickGenerated' or 'PickCompleted' status to dispatch. " +
                $"Current: '{order.Status}'.");

        var pickTask = await _pickRepo.GetByTransferOrderIdAsync(transferOrderId)
            ?? throw new TransferBusinessException("No pick task found for this transfer order.");

        if (pickTask.Status != "Completed")
            throw new TransferBusinessException("Pick task must be completed before dispatching.");

        var pickItems = (await _pickRepo.GetItemsByPickTaskIdAsync(pickTask.Id)).ToList();

        try
        {
            _uow.BeginTransaction();

            // ?? Generate dispatch number DN-YYYY-XXXXX ????????????????????????
            var dispatchId = Guid.NewGuid();
            string year = DateTime.UtcNow.Year.ToString();
            string seq = dispatchId.ToString("N")[..5].ToUpper();
            var dispatch = new DispatchDetail
            {
                Id = dispatchId,
                TransferOrderId = transferOrderId,
                DispatchNumber = $"DN-{year}-{seq}",
                DispatchDate = DateTime.UtcNow,
                Status = "Dispatched"
            };
            await _dispatchRepo.CreateAsync(dispatch);

            // ?? Reduce stock + create TRANSFER_OUT transactions ???????????????
            foreach (var item in pickItems)
            {
                await _transferRepo.ReduceStockAsync(
                    item.ProductId, item.BinId, item.LotNumber, item.AllocatedQty);

                await _transferRepo.InsertStockTransactionAsync(new StockTransaction
                {
                    Id = Guid.NewGuid(),
                    ProductId = item.ProductId,
                    BinId = item.BinId,
                    LotNumber = item.LotNumber,
                    Quantity = item.AllocatedQty,
                    TransactionType = "TRANSFER_OUT",
                    ReferenceId = transferOrderId,
                    TransactionDate = DateTime.UtcNow
                });
            }

            // ?? Release soft reservations ?????????????????????????????????????
            await _reservationRepo.ReleaseByReferenceIdAsync(transferOrderId);

            // ?? Advance order status ? Dispatched ?????????????????????????????
            await _transferRepo.UpdateOrderStatusAsync(transferOrderId, "Dispatched");

            _uow.Commit();
            return dispatchId;
        }
        catch
        {
            _uow.Rollback();
            throw;
        }
    }
}
