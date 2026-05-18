using System.Security.Claims;
using ElectronicsStore.Application.DTOs;
using ElectronicsStore.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicsStore.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<ActionResult<CartDto>> GetCart()
        {
            return Ok(await _cartService.GetCartAsync(GetCurrentUserId()));
        }

        [HttpPost("add")]
        public async Task<ActionResult<CartDto>> AddToCart([FromBody] AddToCartDto dto)
        {
            try
            {
                return Ok(await _cartService.AddToCartAsync(GetCurrentUserId(), dto));
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPut("update/{itemId:int}")]
        public async Task<ActionResult<CartDto>> UpdateQuantity(int itemId, [FromBody] UpdateCartItemDto dto)
        {
            try
            {
                return Ok(await _cartService.UpdateQuantityAsync(GetCurrentUserId(), itemId, dto));
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("remove/{itemId:int}")]
        public async Task<ActionResult<CartDto>> RemoveFromCart(int itemId)
        {
            try
            {
                return Ok(await _cartService.RemoveFromCartAsync(GetCurrentUserId(), itemId));
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            await _cartService.ClearCartAsync(GetCurrentUserId());
            return NoContent();
        }

        [HttpPost("confirm")]
        public async Task<ActionResult<ReservationDto>> ConfirmCart()
        {
            try
            {
                return Ok(await _cartService.ConfirmCartAsync(GetCurrentUserId()));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private int GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(claim, out var userId))
            {
                throw new UnauthorizedAccessException("User identifier claim is missing.");
            }

            return userId;
        }
    }
}
