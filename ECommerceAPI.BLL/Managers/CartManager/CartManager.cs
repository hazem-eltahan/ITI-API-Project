using ECommerceAPI.Common;
using ECommerceAPI.DAL;
using FluentValidation;

namespace ECommerceAPI.BLL
{
    public interface ICartManager
    {
        Task<GeneralResult<CartReadDto>> GetCartAsync(string userId);
        Task<GeneralResult> AddToCartAsync(string userId, AddToCartDto dto);
        Task<GeneralResult> UpdateCartItemAsync(string userId, UpdateCartItemDto dto);
        Task<GeneralResult> RemoveFromCartAsync(string userId, int productId);
    }

    public class CartManager : ICartManager
    {
        private readonly IUnitOfWork _uow;
        private readonly IValidator<AddToCartDto> _addValidator;
        private readonly IValidator<UpdateCartItemDto> _updateValidator;

        public CartManager(IUnitOfWork uow, IValidator<AddToCartDto> addValidator, IValidator<UpdateCartItemDto> updateValidator)
        {
            _uow = uow;
            _addValidator = addValidator;
            _updateValidator = updateValidator;
        }

        public async Task<GeneralResult<CartReadDto>> GetCartAsync(string userId)
        {
            var items = await _uow.CartRepository.GetUserCartAsync(userId);
            var cart = new CartReadDto
            {
                Items = items.Select(i => new CartItemReadDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    UnitPrice = i.Product.Price,
                    Quantity = i.Quantity,
                    ProductImagePath = i.Product.ImagePath
                })
            };
            return GeneralResult<CartReadDto>.SuccessResult(cart);
        }

        public async Task<GeneralResult> AddToCartAsync(string userId, AddToCartDto dto)
        {
            var v = await _addValidator.ValidateAsync(dto);
            if (!v.IsValid)
                return GeneralResult.Fail(v.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => new Errors { Code = e.ErrorCode, Description = e.ErrorMessage }).ToList()));

            var product = await _uow.ProductRepository.GetByIdAsync(dto.ProductId);
            if (product == null) return GeneralResult.NotFound("Product not found.");
            if (product.Stock < dto.Quantity) return GeneralResult.Fail("Insufficient stock.");

            var existing = await _uow.CartRepository.GetCartItemAsync(userId, dto.ProductId);
            if (existing != null)
            {
                existing.Quantity += dto.Quantity;
                _uow.CartRepository.Update(existing);
            }
            else
            {
                _uow.CartRepository.Insert(new CartItem { UserId = userId, ProductId = dto.ProductId, Quantity = dto.Quantity });
            }

            await _uow.SaveChangesAsync();
            return GeneralResult.SuccessResult("Item added to cart.");
        }

        public async Task<GeneralResult> UpdateCartItemAsync(string userId, UpdateCartItemDto dto)
        {
            var v = await _updateValidator.ValidateAsync(dto);
            if (!v.IsValid)
                return GeneralResult.Fail(v.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => new Errors { Code = e.ErrorCode, Description = e.ErrorMessage }).ToList()));

            var item = await _uow.CartRepository.GetCartItemAsync(userId, dto.ProductId);
            if (item == null) return GeneralResult.NotFound("Cart item not found.");

            var product = await _uow.ProductRepository.GetByIdAsync(dto.ProductId);
            if (product == null) return GeneralResult.NotFound("Product not found.");
            if (product.Stock < dto.Quantity) return GeneralResult.Fail("Insufficient stock.");

            item.Quantity = dto.Quantity;
            _uow.CartRepository.Update(item);
            await _uow.SaveChangesAsync();
            return GeneralResult.SuccessResult("Cart updated.");
        }

        public async Task<GeneralResult> RemoveFromCartAsync(string userId, int productId)
        {
            var item = await _uow.CartRepository.GetCartItemAsync(userId, productId);
            if (item == null) return GeneralResult.NotFound("Cart item not found.");
            _uow.CartRepository.Delete(item);
            await _uow.SaveChangesAsync();
            return GeneralResult.SuccessResult("Item removed from cart.");
        }
    }
}
