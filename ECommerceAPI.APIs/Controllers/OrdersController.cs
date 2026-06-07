using ECommerceAPI.BLL;
using ECommerceAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.APIs.Controllers
{
    [Route("api/orders")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderManager _orderManager;

        public OrdersController(IOrderManager orderManager)
        {
            _orderManager = orderManager;
        }

        [HttpPost]
        public async Task<ActionResult<GeneralResult<OrderReadDto>>> PlaceOrder([FromBody] PlaceOrderDto dto)
        {
            var userId = ClaimsHelper.GetUserId(User);
            var result = await _orderManager.PlaceOrderAsync(userId, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        public async Task<ActionResult<GeneralResult<IEnumerable<OrderReadDto>>>> GetOrderHistory()
        {
            var userId = ClaimsHelper.GetUserId(User);
            var result = await _orderManager.GetOrderHistoryAsync(userId);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GeneralResult<OrderReadDto>>> GetOrderById([FromRoute] int id)
        {
            var userId = ClaimsHelper.GetUserId(User);
            var result = await _orderManager.GetOrderByIdAsync(userId, id);
            return result.Success ? Ok(result) : NotFound(result);
        }
    }
}
