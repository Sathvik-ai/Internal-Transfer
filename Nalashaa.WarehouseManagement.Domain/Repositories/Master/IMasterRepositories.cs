using Nalashaa.WarehouseManagement.Domain.Entities.Master;
using Nalashaa.WarehouseManagement.Domain.Repositories;

namespace Nalashaa.WarehouseManagement.Domain.Repositories.Master;

public interface IFacilityTypeRepository : IBaseRepository<FacilityType> { }

public interface IFacilityRepository : IBaseRepository<Facility>
{
    Task<IEnumerable<Facility>> GetByTypeAsync(string facilityTypeName);
}

public interface IUomRepository : IBaseRepository<Uom> { }

public interface IProductRepository : IBaseRepository<Product>
{
    Task<Product?> GetByCodeAsync(string code);
    Task<IEnumerable<Product>> SearchAsync(string search);
}

public interface ISupplierRepository : IBaseRepository<Supplier> { }
public interface IRackRepository : IBaseRepository<Rack> { }
public interface IBinRepository : IBaseRepository<Bin> { }
public interface IBomHeaderRepository : IBaseRepository<BomHeader> { }
public interface IBomComponentRepository : IBaseRepository<BomComponent>
{
    Task<IEnumerable<dynamic>> GetByBomHeaderIdAsync(Guid bomHeaderId);
}
public interface IReasonCodeRepository : IBaseRepository<ReasonCode> { }
public interface IWarehouseRepository : IBaseRepository<Warehouse> { }
