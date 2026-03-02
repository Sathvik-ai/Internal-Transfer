using Microsoft.AspNetCore.Mvc;
using Nalashaa.WarehouseManagement.InternalTransfer.Api.Models;
using Nalashaa.WarehouseManagement.Service.Interfaces.InternalTransfer;

namespace Nalashaa.WarehouseManagement.InternalTransfer.Api.Controllers;

[ApiController]
[Route("api/v1/picks")]
public class PickController : ControllerBase
{
    private readonly IPickService _service;

    public PickController(IPickService service) => _service = service;

    [HttpPost("{id:guid}/scan")]
    public async Task<IActionResult> Scan(Guid id, [FromBody] ScanBarcodeRequest request)
    {
        await _service.ScanItemAsync(id, request.ProductCode, request.LotNumber, request.ScannedQuantity);
        return Ok(new { message = "Item scanned successfully." });
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id)
    {
        await _service.CompletePickTaskAsync(id);
        return Ok(new { message = "Pick task completed." });
    }
}
