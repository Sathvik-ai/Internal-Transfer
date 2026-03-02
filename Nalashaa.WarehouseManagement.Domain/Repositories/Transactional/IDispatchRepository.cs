using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;

namespace Nalashaa.WarehouseManagement.Domain.Repositories.Transactional;

public interface IDispatchRepository
{
    Task<DispatchDetail?> GetByTransferOrderIdAsync(Guid transferOrderId);
    Task<IEnumerable<DispatchNoteRow>> GetDispatchNoteRowsAsync(Guid transferOrderId);
    Task<Guid> CreateAsync(DispatchDetail detail);
    Task UpdateStatusAsync(Guid id, string status);
}

public class DispatchNoteRow
{
    public Guid TransferOrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string DispatchNumber { get; set; } = string.Empty;
    public DateTime DispatchDate { get; set; }
    public string SourceFacilityName { get; set; } = string.Empty;
    public string DestinationFacilityName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string Uom { get; set; } = string.Empty;
    public string LotNumber { get; set; } = string.Empty;
    public decimal DispatchedQty { get; set; }
}
