using Microsoft.AspNetCore.Mvc;
using Nalashaa.WarehouseManagement.Domain.Entities.Transactional;
using Nalashaa.WarehouseManagement.InternalTransfer.Api.Models;
using Nalashaa.WarehouseManagement.InternalTransfer.Api.Services;
using Nalashaa.WarehouseManagement.Service.Interfaces.InternalTransfer;

namespace Nalashaa.WarehouseManagement.InternalTransfer.Api.Controllers;

[ApiController]
[Route("api/v1/transfers")]
public class TransferController : ControllerBase
{
    private readonly ITransferService _service;
    private readonly IDispatchService _dispatchService;

    public TransferController(ITransferService service, IDispatchService dispatchService)
    {
        _service = service;
        _dispatchService = dispatchService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllSummaryAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var order = await _service.GetByIdAsync(id);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTransferRequest request)
    {
        var order = new InternalTransferOrder
        {
            SourceFacilityId = request.SourceFacilityId,
            DestinationFacilityId = request.DestinationFacilityId,
            PartialDispatchAllowed = request.PartialDispatchAllowed
        };

        var items = request.Items.Select(i => new InternalTransferOrderItem
        {
            ProductId = i.ProductId,
            RequestedQty = i.RequestedQty
        });

        var result = await _service.CreateTransferAsync(order, items);

        return CreatedAtAction(nameof(GetById), new { id = result.PrimaryOrderId }, new
        {
            id = result.PrimaryOrderId,
            backOrderId = result.BackOrderId,
            message = result.BackOrderId.HasValue
                ? "Transfer order created. A back-order was also created for the shortfall quantity."
                : "Transfer order created successfully."
        });
    }

    [HttpPost("{id:guid}/generate-pick")]
    public async Task<IActionResult> GeneratePick(Guid id)
    {
        await _service.GeneratePickAsync(id);
        return Ok(new { message = "Pick task generated successfully." });
    }

    [HttpGet("{id:guid}/dispatch-note")]
    public async Task<IActionResult> DispatchNote(Guid id)
    {
        var rows = (await _dispatchService.GetDispatchNoteAsync(id)).ToList();
        byte[] pdf = DispatchNoteDocument.Generate(rows);
        string fileName = $"DispatchNote-{rows[0].DispatchNumber}.pdf";
        return File(pdf, "application/pdf", fileName);
    }
}
