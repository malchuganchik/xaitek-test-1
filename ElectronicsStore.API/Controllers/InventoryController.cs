using ElectronicsStore.Application.DTOs;
using ElectronicsStore.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicsStore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly InventoryService _inventoryService;

        public InventoryController(InventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpGet("branch/{branchId:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<InventoryDto>>> GetInventoryByBranch(int branchId)
        {
            return Ok(await _inventoryService.GetInventoryByBranchAsync(branchId));
        }

        [HttpGet("branch/{branchId:int}/product/{productId:int}/stock")]
        [AllowAnonymous]
        public async Task<ActionResult<int>> GetStockLevel(int branchId, int productId)
        {
            return Ok(await _inventoryService.CheckStockLevelAsync(productId, branchId));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<InventoryDto>> CreateInventory([FromBody] InventoryDto inventoryDto)
        {
            var createdInventory = await _inventoryService.CreateInventoryAsync(inventoryDto);
            return CreatedAtAction(
                nameof(GetInventoryByBranch),
                new { branchId = createdInventory.BranchId },
                createdInventory);
        }

        [HttpPut("branch/{branchId:int}/product/{productId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateInventory(int branchId, int productId, [FromBody] InventoryDto inventoryDto)
        {
            if (branchId != inventoryDto.BranchId || productId != inventoryDto.ProductId)
            {
                return BadRequest();
            }

            await _inventoryService.UpdateInventoryAsync(inventoryDto);
            return NoContent();
        }
    }
}
