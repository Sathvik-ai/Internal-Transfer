using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;

namespace Nalashaa.WarehouseManagement.Domain.Repositories.Transactional;

public interface IStockReservationRepository
{
    Task<IEnumerable<StockReservation>> GetByReferenceIdAsync(Guid referenceId);
    Task AddAsync(StockReservation reservation);
    Task ReleaseByReferenceIdAsync(Guid referenceId);
    Task<decimal> GetTotalReservedQtyAsync(Guid productId, Guid binId, string lotNumber);
}
