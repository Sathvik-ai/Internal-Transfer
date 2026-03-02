using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;
using Nalashaa.WarehouseManagement.Domain.Exceptions;
using Nalashaa.WarehouseManagement.Domain.Repositories.Transactional;
using Nalashaa.WarehouseManagement.Infrastructure.Common;
using Nalashaa.WarehouseManagement.Service.Interfaces.InternalTransfer;

namespace Nalashaa.WarehouseManagement.Service.Services.InternalTransfer;

public class TransferService : ITransferService
{
    private readonly IInternalTransferRepository _transferRepo;
    private readonly IStockReservationRepository _reservationRepo;
    private readonly IPickTaskRepository _pickRepo;
    private readonly IUnitOfWork _uow;

    public TransferService(
        IInternalTransferRepository transferRepo,
        IStockReservationRepository reservationRepo,
        IPickTaskRepository pickRepo,
        IUnitOfWork uow)
    {
        _transferRepo = transferRepo;
        _reservationRepo = reservationRepo;
        _pickRepo = pickRepo;
        _uow = uow;
    }

    public async Task<IEnumerable<TransferOrderSummary>> GetAllSummaryAsync()
        => await _transferRepo.GetAllSummaryAsync();

    public async Task<InternalTransferOrder?> GetByIdAsync(Guid id)
        => await _transferRepo.GetByIdAsync(id);

    // ?????????????????????????????????????????????????????????????????????????
    // CREATE TRANSFER — with partial-dispatch soft-reservation split
    // ?????????????????????????????????????????????????????????????????????????
    public async Task<CreateTransferResult> CreateTransferAsync(
        InternalTransferOrder order,
        IEnumerable<InternalTransferOrderItem> items)
    {
        var itemList = items.ToList();

        if (!itemList.Any())
            throw new TransferBusinessException("Transfer order must contain at least one product.");

        var duplicates = itemList.GroupBy(i => i.ProductId).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        if (duplicates.Any())
            throw new TransferBusinessException("Duplicate products are not allowed in a single transfer order.");

        if (itemList.Any(i => i.RequestedQty <= 0))
            throw new TransferBusinessException("All requested quantities must be greater than zero.");

        // ?? Calculate available qty per product ???????????????????????????????
        var availabilityMap = new Dictionary<Guid, decimal>();
        foreach (var item in itemList)
        {
            var slots = (await _transferRepo.GetEligibleStockFefoAsync(item.ProductId)).ToList();
            decimal totalAvailable = slots.Sum(s => s.AvailableQty - s.ReservedQty - s.LockedQty);
            availabilityMap[item.ProductId] = totalAvailable;
        }

        // ?? Check if any shortfall exists ?????????????????????????????????????
        bool hasShortfall = itemList.Any(i => availabilityMap[i.ProductId] < i.RequestedQty);

        if (hasShortfall && !order.PartialDispatchAllowed)
        {
            var shortfallProduct = itemList.First(i => availabilityMap[i.ProductId] < i.RequestedQty);
            decimal available = availabilityMap[shortfallProduct.ProductId];
            throw new TransferBusinessException(
                $"Quantity not sufficient for placing the single dispatch order. " +
                $"Product {shortfallProduct.ProductId}: requested {shortfallProduct.RequestedQty}, available {available}.");
        }

        try
        {
            _uow.BeginTransaction();

            // ?? Build primary order (available qty) and back-order (shortfall) ?
            var primaryItems = new List<InternalTransferOrderItem>();
            var backOrderItems = new List<InternalTransferOrderItem>();

            foreach (var item in itemList)
            {
                decimal available = availabilityMap[item.ProductId];
                decimal primaryQty = Math.Min(available, item.RequestedQty);
                decimal backQty = item.RequestedQty - primaryQty;

                if (primaryQty > 0)
                    primaryItems.Add(new InternalTransferOrderItem
                    {
                        ProductId = item.ProductId,
                        RequestedQty = primaryQty
                    });

                if (backQty > 0)
                    backOrderItems.Add(new InternalTransferOrderItem
                    {
                        ProductId = item.ProductId,
                        RequestedQty = backQty
                    });
            }

            // ?? Persist primary order ?????????????????????????????????????????
            var primaryOrder = BuildOrderHeader(order);
            await _transferRepo.CreateOrderAsync(primaryOrder);
            foreach (var item in primaryItems)
            {
                item.Id = Guid.NewGuid();
                item.TransferOrderId = primaryOrder.Id;
                item.AllocatedQty = 0;
                item.Status = "Pending";
                await _transferRepo.AddOrderItemAsync(item);
            }

            // ?? Soft-lock stock for primary order items ???????????????????????
            foreach (var item in primaryItems)
            {
                decimal remaining = item.RequestedQty;
                var slots = (await _transferRepo.GetEligibleStockFefoAsync(item.ProductId)).ToList();
                foreach (var slot in slots)
                {
                    if (remaining <= 0) break;
                    decimal free = slot.AvailableQty - slot.ReservedQty - slot.LockedQty;
                    decimal toLock = Math.Min(free, remaining);
                    await _transferRepo.LockStockAsync(item.ProductId, slot.BinId, slot.LotNumber, toLock);
                    remaining -= toLock;
                }
            }

            // ?? Persist back-order if needed ??????????????????????????????????
            Guid? backOrderId = null;
            if (backOrderItems.Any())
            {
                var backOrder = BuildOrderHeader(order);
                backOrder.OrderNumber = $"ITO-{DateTime.UtcNow:yyyyMMddHHmmss}-{backOrder.Id.ToString()[..4].ToUpper()}-BO";
                await _transferRepo.CreateOrderAsync(backOrder);
                foreach (var item in backOrderItems)
                {
                    item.Id = Guid.NewGuid();
                    item.TransferOrderId = backOrder.Id;
                    item.AllocatedQty = 0;
                    item.Status = "Pending";
                    await _transferRepo.AddOrderItemAsync(item);
                }
                backOrderId = backOrder.Id;
            }

            _uow.Commit();
            return new CreateTransferResult { PrimaryOrderId = primaryOrder.Id, BackOrderId = backOrderId };
        }
        catch
        {
            _uow.Rollback();
            throw;
        }
    }

    // ?????????????????????????????????????????????????????????????????????????
    // GENERATE PICK — FEFO + Balanced Bin Allocation
    // ?????????????????????????????????????????????????????????????????????????
    public async Task GeneratePickAsync(Guid transferOrderId)
    {
        var order = await _transferRepo.GetByIdAsync(transferOrderId)
            ?? throw new InvalidOperationException($"Transfer order {transferOrderId} not found.");

        if (order.Status != "Draft" && order.Status != "Confirmed")
            throw new TransferBusinessException(
                $"Cannot generate pick for an order in '{order.Status}' status.");

        var orderItems = (await _transferRepo.GetItemsByOrderIdAsync(transferOrderId)).ToList();
        if (!orderItems.Any())
            throw new TransferBusinessException("Transfer order has no items.");

        try
        {
            _uow.BeginTransaction();

            // ?? BOM explosion ?????????????????????????????????????????????????
            var effectiveItems = new List<(InternalTransferOrderItem OrderItem, decimal RequiredQty)>();
            foreach (var item in orderItems)
            {
                var bomComponents = (await _transferRepo.ExplodeBomAsync(item.ProductId)).ToList();
                if (bomComponents.Any())
                {
                    foreach (var comp in bomComponents)
                        effectiveItems.Add((
                            new InternalTransferOrderItem
                            {
                                Id = item.Id,
                                ProductId = comp.ProductId,
                                RequestedQty = item.RequestedQty * comp.QuantityRequired,
                                TransferOrderId = transferOrderId
                            },
                            item.RequestedQty * comp.QuantityRequired));
                }
                else
                {
                    effectiveItems.Add((item, item.RequestedQty));
                }
            }

            // ?? FEFO stock allocation per effective item ???????????????????????
            var allocations = new List<(InternalTransferOrderItem OrderItem, StockLedger Slot, decimal AllocQty)>();

            foreach (var (orderItem, requiredQty) in effectiveItems)
            {
                // FEFO: oldest lot first, smallest available bin within same lot
                var eligibleSlots = (await _transferRepo.GetEligibleStockFefoAsync(orderItem.ProductId)).ToList();

                decimal remaining = requiredQty;

                foreach (var slot in eligibleSlots)
                {
                    if (remaining <= 0) break;

                    decimal available = slot.AvailableQty - slot.ReservedQty - slot.LockedQty;
                    if (available <= 0) continue;

                    decimal toAllocate = Math.Min(available, remaining);
                    allocations.Add((orderItem, slot, toAllocate));
                    remaining -= toAllocate;
                }

                if (remaining > 0 && !order.PartialDispatchAllowed)
                    throw new TransferBusinessException(
                        $"Insufficient stock for product {orderItem.ProductId}. " +
                        $"Shortfall: {remaining}. Partial dispatch is not allowed.");
            }

            // ?? Soft reserve + unlock locked qty ?????????????????????????????
            foreach (var (orderItem, slot, allocQty) in allocations)
            {
                var reservation = new StockReservation
                {
                    Id = Guid.NewGuid(),
                    ProductId = orderItem.ProductId,
                    BinId = slot.BinId,
                    LotNumber = slot.LotNumber,
                    ReservedQty = allocQty,
                    ReferenceType = "Transfer",
                    ReferenceId = transferOrderId,
                    CreatedDate = DateTime.UtcNow
                };
                await _reservationRepo.AddAsync(reservation);

                // Unlock the qty that was soft-locked during CreateTransfer
                await _transferRepo.UnlockStockAsync(orderItem.ProductId, slot.BinId, slot.LotNumber, allocQty);
            }

            // ?? Create PickTask header ????????????????????????????????????????
            var pickTask = new PickTask
            {
                Id = Guid.NewGuid(),
                TransferOrderId = transferOrderId,
                AssignedUserId = null,
                Status = "Pending",
                CreatedDate = DateTime.UtcNow
            };
            await _pickRepo.CreatePickTaskAsync(pickTask);

            // ?? Create PickTaskItems — one row per bin/lot allocation ?????????
            foreach (var (orderItem, slot, allocQty) in allocations)
            {
                var pickItem = new PickTaskItem
                {
                    Id = Guid.NewGuid(),
                    PickTaskId = pickTask.Id,
                    ProductId = orderItem.ProductId,
                    BinId = slot.BinId,
                    RackId = slot.RackId,
                    LotNumber = slot.LotNumber,
                    RequiredQty = allocQty,
                    AllocatedQty = allocQty,
                    Status = "Allocated"
                };
                await _pickRepo.AddPickTaskItemAsync(pickItem);
            }

            // ?? Update order item allocated qty ???????????????????????????????
            foreach (var item in orderItems)
            {
                var allocated = allocations
                    .Where(a => a.OrderItem.ProductId == item.ProductId && a.OrderItem.Id == item.Id)
                    .Sum(a => a.AllocQty);

                string itemStatus = allocated >= item.RequestedQty ? "Allocated" : "PartiallyAllocated";
                await _transferRepo.UpdateOrderItemAllocatedQtyAsync(item.Id, allocated, itemStatus);
            }

            await _transferRepo.UpdateOrderStatusAsync(transferOrderId, "PickGenerated");
            _uow.Commit();
        }
        catch
        {
            _uow.Rollback();
            throw;
        }
    }

    // ?????????????????????????????????????????????????????????????????????????
    private static InternalTransferOrder BuildOrderHeader(InternalTransferOrder template)
    {
        var id = Guid.NewGuid();
        return new InternalTransferOrder
        {
            Id = id,
            OrderNumber = $"ITO-{DateTime.UtcNow:yyyyMMddHHmmss}-{id.ToString()[..4].ToUpper()}",
            SourceFacilityId = template.SourceFacilityId,
            DestinationFacilityId = template.DestinationFacilityId,
            PartialDispatchAllowed = template.PartialDispatchAllowed,
            Status = "Draft",
            CreatedDate = DateTime.UtcNow
        };
    }
}
