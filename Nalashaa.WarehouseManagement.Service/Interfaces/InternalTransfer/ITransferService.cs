using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;
using Nalashaa.WarehouseManagement.Domain.Repositories.Transactional;

namespace Nalashaa.WarehouseManagement.Service.Interfaces.InternalTransfer;

public interface ITransferService
{
    Task<IEnumerable<TransferOrderSummary>> GetAllSummaryAsync();
    Task<InternalTransferOrder?> GetByIdAsync(Guid id);

    /// <summary>
    /// Creates a transfer order applying partial-dispatch split logic.
    /// Returns the primary order ID (and a secondary ID when stock is split).
    /// </summary>
    Task<CreateTransferResult> CreateTransferAsync(
        InternalTransferOrder order,
        IEnumerable<InternalTransferOrderItem> items);

    Task GeneratePickAsync(Guid transferOrderId);
}

public class CreateTransferResult
{
    public Guid PrimaryOrderId { get; init; }
    /// <summary>Non-null when a partial back-order was created for the shortfall qty.</summary>
    public Guid? BackOrderId { get; init; }
}
