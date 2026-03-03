namespace Nalashaa.WarehouseManagement.Domain.Entities.Master;

public class FacilityType
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class Facility
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? CompanyId { get; set; }
    public Guid FacilityTypeId { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string Status { get; set; } = "Active";
}

public class Warehouse
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public Guid FacilityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? State { get; set; }
    public string Type { get; set; } = string.Empty;
    public decimal CapacityUnits { get; set; }
    public string Status { get; set; } = "Active";
}

public class Uom
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class Product
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public Guid UomId { get; set; }
    public string FdaCompliance { get; set; } = "No";
    public string LotTracked { get; set; } = "No";
    public string Serialized { get; set; } = "No";
    public int ReorderLevel { get; set; }
    public int SafetyStock { get; set; }
    public int MaxStockLevel { get; set; }
    public int LeadTimeDays { get; set; }
    public string? PreferredSupplierId { get; set; }
    public decimal UnitPrice { get; set; }
}

public class Supplier
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string FdaRegistered { get; set; } = "No";
    public string? ContactEmail { get; set; }
    public int LeadTimeDays { get; set; }
    public string QualityRating { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
}

public class Rack
{
    public Guid Id { get; set; }
    public Guid FacilityId { get; set; }
    public string Code { get; set; } = string.Empty;
}

public class Bin
{
    public Guid Id { get; set; }
    public Guid RackId { get; set; }
    public string Code { get; set; } = string.Empty;
    public decimal Capacity { get; set; }
}

public class BomHeader
{
    public Guid Id { get; set; }
    public string BOM_Code { get; set; } = string.Empty;
    public Guid Finished_Good { get; set; }
    public string Revision { get; set; } = "R1";
    public DateTime Effective_Date { get; set; }
    public string Status { get; set; } = "Active";
}

public class BomComponent
{
    public Guid Id { get; set; }
    public Guid BomHeaderId { get; set; }
    public Guid ComponentProductId { get; set; }
    public decimal Qty_per_Unit { get; set; }
    public string Scrap_Percentage { get; set; } = string.Empty;
    public string IsCritical { get; set; } = "No";
}

public class ReasonCode
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
