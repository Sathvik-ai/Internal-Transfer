using Dapper;
using Nalashaa.WarehouseManagement.Domain.Entities.Master;
using Nalashaa.WarehouseManagement.Domain.Repositories.Master;
using Nalashaa.WarehouseManagement.Infrastructure.Common;
using Nalashaa.WarehouseManagement.Infrastructure.Constants;

namespace Nalashaa.WarehouseManagement.Infrastructure.Repositories.Master;

public class FacilityTypeRepository : BaseRepository<FacilityType>, IFacilityTypeRepository
{
    public FacilityTypeRepository(IUnitOfWork unitOfWork) : base(unitOfWork, "[Master].[FacilityTypes]") { }
    public override async Task<int> AddAsync(FacilityType entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.FacilityType_Insert, entity, _unitOfWork.Transaction);
    public override async Task<int> UpdateAsync(FacilityType entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.FacilityType_Update, entity, _unitOfWork.Transaction);
}

public class FacilityRepository : BaseRepository<Facility>, IFacilityRepository
{
    public FacilityRepository(IUnitOfWork unitOfWork) : base(unitOfWork, "[Master].[Facilities]") { }
    public override async Task<int> AddAsync(Facility entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.Facility_Insert, entity, _unitOfWork.Transaction);
    public override async Task<int> UpdateAsync(Facility entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.Facility_Update, entity, _unitOfWork.Transaction);

    public async Task<IEnumerable<Facility>> GetByTypeAsync(string facilityTypeName)
        => await _unitOfWork.Connection.QueryAsync<Facility>(
               SqlConstants.Facility_GetByType,
               new { Type = facilityTypeName },
               transaction: _unitOfWork.Transaction);
}

public class UomRepository : BaseRepository<Uom>, IUomRepository
{
    public UomRepository(IUnitOfWork unitOfWork) : base(unitOfWork, "[Master].[Uoms]") { }
    public override async Task<int> AddAsync(Uom entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.Uom_Insert, entity, _unitOfWork.Transaction);
    public override async Task<int> UpdateAsync(Uom entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.Uom_Update, entity, _unitOfWork.Transaction);
}

public class ProductRepository : BaseRepository<Product>, IProductRepository
{
    public ProductRepository(IUnitOfWork unitOfWork) : base(unitOfWork, "[Master].[Products]") { }
    public override async Task<int> AddAsync(Product entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.Product_Insert, entity, _unitOfWork.Transaction);
    public override async Task<int> UpdateAsync(Product entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.Product_Update, entity, _unitOfWork.Transaction);

    public async Task<Product?> GetByCodeAsync(string code)
        => await _unitOfWork.Connection.QuerySingleOrDefaultAsync<Product>(
               SqlConstants.Product_GetByCode,
               new { Code = code },
               transaction: _unitOfWork.Transaction);

    public async Task<IEnumerable<Product>> SearchAsync(string search)
        => await _unitOfWork.Connection.QueryAsync<Product>(
               SqlConstants.Product_Search,
               new { Search = $"%{search}%" },
               transaction: _unitOfWork.Transaction);
}

public class SupplierRepository : BaseRepository<Supplier>, ISupplierRepository
{
    public SupplierRepository(IUnitOfWork unitOfWork) : base(unitOfWork, "[Master].[Suppliers]") { }
    public override async Task<int> AddAsync(Supplier entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.Supplier_Insert, entity, _unitOfWork.Transaction);
    public override async Task<int> UpdateAsync(Supplier entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.Supplier_Update, entity, _unitOfWork.Transaction);
}

public class RackRepository : BaseRepository<Rack>, IRackRepository
{
    public RackRepository(IUnitOfWork unitOfWork) : base(unitOfWork, "[Master].[Racks]") { }
    public override async Task<int> AddAsync(Rack entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.Rack_Insert, entity, _unitOfWork.Transaction);
    public override async Task<int> UpdateAsync(Rack entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.Rack_Update, entity, _unitOfWork.Transaction);
}

public class BinRepository : BaseRepository<Bin>, IBinRepository
{
    public BinRepository(IUnitOfWork unitOfWork) : base(unitOfWork, "[Master].[Bins]") { }
    public override async Task<int> AddAsync(Bin entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.Bin_Insert, entity, _unitOfWork.Transaction);
    public override async Task<int> UpdateAsync(Bin entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.Bin_Update, entity, _unitOfWork.Transaction);
}

public class BomHeaderRepository : BaseRepository<BomHeader>, IBomHeaderRepository
{
    public BomHeaderRepository(IUnitOfWork unitOfWork) : base(unitOfWork, "[Master].[BomHeader]") { }
    public override async Task<int> AddAsync(BomHeader entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.BomHeader_Insert, entity, _unitOfWork.Transaction);
    public override async Task<int> UpdateAsync(BomHeader entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.BomHeader_Update, entity, _unitOfWork.Transaction);
}

public class BomComponentRepository : BaseRepository<BomComponent>, IBomComponentRepository
{
    public BomComponentRepository(IUnitOfWork unitOfWork) : base(unitOfWork, "[Master].[BomComponents]") { }
    public override async Task<int> AddAsync(BomComponent entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.BomComponent_Insert, entity, _unitOfWork.Transaction);
    public override async Task<int> UpdateAsync(BomComponent entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.BomComponent_Update, entity, _unitOfWork.Transaction);

    public async Task<IEnumerable<dynamic>> GetByBomHeaderIdAsync(Guid bomHeaderId)
        => await _unitOfWork.Connection.QueryAsync<dynamic>(
               SqlConstants.BomComponent_GetByBomHeaderId,
               new { BomHeaderId = bomHeaderId },
               transaction: _unitOfWork.Transaction);
}

public class ReasonCodeRepository : BaseRepository<ReasonCode>, IReasonCodeRepository
{
    public ReasonCodeRepository(IUnitOfWork unitOfWork) : base(unitOfWork, "[Master].[ReasonCodes]") { }
    public override async Task<int> AddAsync(ReasonCode entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.ReasonCode_Insert, entity, _unitOfWork.Transaction);
    public override async Task<int> UpdateAsync(ReasonCode entity) => await _unitOfWork.Connection.ExecuteAsync(SqlConstants.ReasonCode_Update, entity, _unitOfWork.Transaction);
}
