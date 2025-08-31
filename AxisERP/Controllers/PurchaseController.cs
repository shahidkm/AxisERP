using AxisERP.DTOs.PurchaseDto;
using AxisERP.Services.PurchaseServices;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PurchaseController : ControllerBase
{
    private readonly IPurchaseService _purchaseService;

    public PurchaseController(IPurchaseService purchaseService)
    {
        _purchaseService = purchaseService;
    }

    [HttpPost("create-purchase")]
    public async Task<IActionResult> CreatePurchase([FromBody] CreatePurchaseDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _purchaseService.CreatePurchaseAsync(dto);
        return Ok(result);
    }
}
