using AutoMapper;
using Core.Interfaces.Services;
using Core.Models.Request.CartRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Models.Presenter.Cart;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class CartController(ICartService cartService, IMapper mapper) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet("user-cart")]
        public async Task<IActionResult> GetCartByUserId([FromQuery] GetUserCartPresenter pre)
        {
            var model = new GetUserCartRequest(pre.UserId,pre.IsWishlist);
            var response = await cartService.GetUserCart(model);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart(AddToCartPresenter pre)
        {
            var model = mapper.Map<AddToCartRequest>(pre);
            await cartService.AddToCart(model);
            return Ok(new { message = "Item added to cart successfully." });
        }
        [AllowAnonymous]
        [HttpPost("remove")]
        public async Task<IActionResult> Remove([FromBody]RemoveCartItemPresenter pre)
        {
            var model = mapper.Map<RemoveCartItemRequest>(pre);
            await  cartService.RemoveFromCart(model);

            return Ok(new { message = "Item remove successfully." });
        }
        [AllowAnonymous]
        [HttpPost("update")]
        public async Task<IActionResult> UpdateItem(UpdateCartItemPresenter pre)
        {
            var userId = Request.Headers["userId"].FirstOrDefault();

            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest("User ID is required");
            }

            var model = mapper.Map<UpdateItemsRequest>(pre);
            model.UserId = int.Parse(userId);
            await cartService.UpdateItems(model);
            return Ok(new { message = "Item updated successfully." });
        }
    }
}
