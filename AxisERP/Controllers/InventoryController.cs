using AxisERP.DTOs.InventoryDtos;
using AxisERP.Models;
using AxisERP.Services.InventoryServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AxisERP.Controllers.Inventory
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _service;

        public InventoryController(IInventoryService service)
        {
            _service = service;
        }

        // ---------- Ledger Group ----------
        [HttpGet("ledger-groups")]
        public async Task<IActionResult> GetAllLedgerGroups()
        {
            try
            {
                var result = await _service.GetAllLedgerGroupAsync();
                return Ok(new { success = true, message = "Ledger groups retrieved successfully", data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("ledger-groups/{id}")]
        public async Task<IActionResult> GetLedgerGroup(int id)
        {
            var group = await _service.GetLedgerGroupByIdAsync(id);
            if (group == null)
                return NotFound(new { success = false, message = "Ledger group not found" });

            return Ok(new { success = true, message = "Ledger group retrieved successfully", data = group });
        }

        [HttpPost("ledger-groups")]
        public async Task<IActionResult> AddLedgerGroup([FromBody] CreateLedgerGroupDto group)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Invalid input data" });
            var pgroup = await _service.GetLedgerGroupByIdAsync((int)group.ParentGroupId);
            if (group != null)
            {
                var response = await _service.AddLedgerGroupAsync(group);
                return Ok(new { success = true, message = response });
            }
            return BadRequest(new { success = false, message = "Parent group not found" });
        }

        [HttpPut("ledger-groups/{id}")]
        public async Task<IActionResult> UpdateLedgerGroup(int id, [FromBody] UpdateLedgerGroupDto group)
        {
            if (id != group.Id)
                return BadRequest(new { success = false, message = "ID mismatch" });

            var response = await _service.UpdateLedgerGroupAsync(group);
            return Ok(new { success = true, message = response });
        }

        [HttpDelete("ledger-groups/{id}")]
        public async Task<IActionResult> DeleteLedgerGroup(int id)
        {
            var response = await _service.DeleteLedgerGroupAsync(id);
            return Ok(new { success = true, message = response });
        }

        // ---------- Ledger ----------
        [HttpGet("ledgers")]
        public async Task<IActionResult> GetAllLedgers()
        {
            var result = await _service.GetAllLedgerAsync();
            return Ok(new { success = true, message = "Ledgers retrieved successfully", data = result });
        }

        [HttpGet("ledgers/{id}")]
        public async Task<IActionResult> GetLedger(int id)
        {
            var ledger = await _service.GetLedgerByIdAsync(id);
            if (ledger == null)
                return NotFound(new { success = false, message = "Ledger not found" });

            return Ok(new { success = true, message = "Ledger retrieved successfully", data = ledger });
        }

        [HttpPost("ledgers")]
        public async Task<IActionResult> AddLedger([FromBody] CreateLedgerDto ledger)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid input data" });
            }
            var group=await _service.GetLedgerGroupByIdAsync(ledger.LedgerGroupId);
            if (group != null)
            {


                var response = await _service.AddLedgerAsync(ledger);
                return Ok(new { success = true, message = response });
            }
            return BadRequest(new { success = false, message = "Ledger group not found." });
        }

        [HttpPut("ledgers/{id}")]
        public async Task<IActionResult> UpdateLedger(int id, [FromBody] UpdateLedgerDto ledger)
        {
            if (id != ledger.Id)
                return BadRequest(new { success = false, message = "ID mismatch" });

            var response = await _service.UpdateLedgerAsync(ledger);
            return Ok(new { success = true, message = response });
        }

        [HttpDelete("ledgers/{id}")]
        public async Task<IActionResult> DeleteLedger(int id)
        {
            var response = await _service.DeleteLedgerAsync(id);
            return Ok(new { success = true, message = response });
        }
    }
}
