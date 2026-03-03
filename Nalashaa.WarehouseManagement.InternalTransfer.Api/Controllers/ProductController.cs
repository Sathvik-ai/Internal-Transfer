using Microsoft.AspNetCore.Mvc;
using Nalashaa.WarehouseManagement.Service.Interfaces.Master;

namespace Nalashaa.WarehouseManagement.InternalTransfer.Api.Controllers;

[ApiController]
[Route("api/v1/products")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IUomService _uomService;

    public ProductController(IProductService productService, IUomService uomService)
    {
        _productService = productService;
        _uomService = uomService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? search)
    {
        var products = string.IsNullOrWhiteSpace(search)
            ? await _productService.GetAllAsync()
            : await _productService.SearchAsync(search);

        var uoms = (await _uomService.GetAllAsync()).ToDictionary(u => u.Id, u => u.Code);

        return Ok(products.Select(p => new
        {
            p.Id,
            Code = p.Sku,
            p.Name,
            p.Category,
            p.FdaCompliance,
            p.LotTracked,
            Uom = uoms.TryGetValue(p.UomId, out var uomCode) ? uomCode : string.Empty
        }));
    }
}
