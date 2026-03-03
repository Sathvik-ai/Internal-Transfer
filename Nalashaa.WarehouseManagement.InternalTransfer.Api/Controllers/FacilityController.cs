using Microsoft.AspNetCore.Mvc;
using Nalashaa.WarehouseManagement.Service.Interfaces.Master;

namespace Nalashaa.WarehouseManagement.InternalTransfer.Api.Controllers;

[ApiController]
[Route("api/v1/facilities")]
public class FacilityController : ControllerBase
{
    private readonly IFacilityService _service;

    public FacilityController(IFacilityService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? type)
    {
        if (!string.IsNullOrWhiteSpace(type))
        {
            var filtered = await _service.GetByTypeAsync(type);
            return Ok(filtered.Select(f => new { f.Id, f.Name, f.Code, f.State, f.Country, f.Status, Type = type }));
        }

        var all = await _service.GetAllAsync();
        return Ok(all.Select(f => new { f.Id, f.Name, f.Code, f.State, f.Country, f.Status }));
    }
}
