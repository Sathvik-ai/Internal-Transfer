using Microsoft.AspNetCore.Mvc;
using Nalashaa.WarehouseManagement.Service.Interfaces.InternalTransfer;

namespace Nalashaa.WarehouseManagement.InternalTransfer.Api.Controllers;

[ApiController]
[Route("api/v1/transfers")]
public class DispatchController : ControllerBase
{
    private readonly IDispatchService _service;

    public DispatchController(IDispatchService service) => _service = service;

    [HttpPost("{id:guid}/dispatch")]
    public async Task<IActionResult> Dispatch(Guid id)
    {
        var dispatchId = await _service.DispatchAsync(id);
        return Ok(new { dispatchId, message = "Transfer dispatched successfully." });
    }
}
