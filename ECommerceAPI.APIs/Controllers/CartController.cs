using ECommerceAPI.BLL;
using ECommerceAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.APIs.Controllers
{
    [Route("api/cart")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartManager _cartManager;

        public CartController(ICartManager cartManager)
        {
            _cartManager = cartManager;
        }

        [HttpGet]
        public async Task<ActionResult<GeneralResult<CartReadDto>>> GetCart()
        {
            var userId = ClaimsHelper.GetUserId(User);
            var result = await _cartManager.GetCartAsync(userId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<GeneralResult>> AddToCart([FromBody] AddToCartDto dto)
        {
            var userId = ClaimsHelper.GetUserId(User);
            var result = await _cartManager.AddToCartAsync(userId, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<ActionResult<GeneralResult>> UpdateCartItem([FromBody] UpdateCartItemDto dto)
        {
            var userId = ClaimsHelper.GetUserId(User);
            var result = await _cartManager.UpdateCartItemAsync(userId, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{productId:int}")]
        public async Task<ActionResult<GeneralResult>> RemoveFromCart([FromRoute] int productId)
        {
            var userId = ClaimsHelper.GetUserId(User);
            var result = await _cartManager.RemoveFromCartAsync(userId, productId);
            return result.Success ? Ok(result) : NotFound(result);
        }
    }
}
