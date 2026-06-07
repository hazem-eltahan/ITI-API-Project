using ECommerceAPI.Common;
using ECommerceAPI.DAL;
using FluentValidation;

namespace ECommerceAPI.BLL
{
    public interface IProductManager
    {
        Task<GeneralResult<PagedResult<ProductReadDto>>> GetFilteredAsync(ProductFilterDto filter);
        Task<GeneralResult<ProductReadDto>> GetByIdAsync(int id);
        Task<GeneralResult<ProductReadDto>> CreateAsync(ProductCreateDto dto);
        Task<GeneralResult<ProductReadDto>> UpdateAsync(ProductEditDto dto);
        Task<GeneralResult> DeleteAsync(int id);
        Task<GeneralResult<ProductReadDto>> UpdateImageAsync(int id, string imagePath);
    }

    public class ProductManager : IProductManager
    {
        private readonly IUnitOfWork _uow;
        private readonly IValidator<ProductCreateDto> _createValidator;
        private readonly IValidator<ProductEditDto> _editValidator;

        public ProductManager(IUnitOfWork uow, IValidator<ProductCreateDto> createValidator, IValidator<ProductEditDto> editValidator)
        {
            _uow = uow;
            _createValidator = createValidator;
            _editValidator = editValidator;
        }

        private static ProductReadDto ToDto(Product p) => new()
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            ImagePath = p.ImagePath,
            CategoryId = p.CategoryId,
            CategoryName = p.Category?.Name
        };

        public async Task<GeneralResult<PagedResult<ProductReadDto>>> GetFilteredAsync(ProductFilterDto filter)
        {
            if (filter.PageNumber < 1) filter.PageNumber = 1;
            if (filter.PageSize < 1) filter.PageSize = 10;

            var (products, total) = await _uow.ProductRepository.GetFilteredAsync(filter.CategoryId, filter.Name, filter.PageNumber, filter.PageSize);
            var paged = new PagedResult<ProductReadDto>
            {
                Items = products.Select(ToDto),
                TotalCount = total,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };
            return GeneralResult<PagedResult<ProductReadDto>>.SuccessResult(paged);
        }

        public async Task<GeneralResult<ProductReadDto>> GetByIdAsync(int id)
        {
            var p = await _uow.ProductRepository.GetByIdWithCategoryAsync(id);
            if (p == null) return GeneralResult<ProductReadDto>.NotFound();
            return GeneralResult<ProductReadDto>.SuccessResult(ToDto(p));
        }

        public async Task<GeneralResult<ProductReadDto>> CreateAsync(ProductCreateDto dto)
        {
            var v = await _createValidator.ValidateAsync(dto);
            if (!v.IsValid)
                return GeneralResult<ProductReadDto>.Fail(v.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => new Errors { Code = e.ErrorCode, Description = e.ErrorMessage }).ToList()));

            var category = await _uow.CategoryRepository.GetByIdAsync(dto.CategoryId);
            if (category == null) return GeneralResult<ProductReadDto>.NotFound("Category not found.");

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                CategoryId = dto.CategoryId
            };
            _uow.ProductRepository.Insert(product);
            await _uow.SaveChangesAsync();
            return GeneralResult<ProductReadDto>.SuccessResult(ToDto(product));
        }

        public async Task<GeneralResult<ProductReadDto>> UpdateAsync(ProductEditDto dto)
        {
            var v = await _editValidator.ValidateAsync(dto);
            if (!v.IsValid)
                return GeneralResult<ProductReadDto>.Fail(v.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => new Errors { Code = e.ErrorCode, Description = e.ErrorMessage }).ToList()));

            var product = await _uow.ProductRepository.GetByIdAsync(dto.Id);
            if (product == null) return GeneralResult<ProductReadDto>.NotFound();

            var category = await _uow.CategoryRepository.GetByIdAsync(dto.CategoryId);
            if (category == null) return GeneralResult<ProductReadDto>.NotFound("Category not found.");

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Stock = dto.Stock;
            product.CategoryId = dto.CategoryId;
            _uow.ProductRepository.Update(product);
            await _uow.SaveChangesAsync();
            return GeneralResult<ProductReadDto>.SuccessResult(ToDto(product));
        }

        public async Task<GeneralResult> DeleteAsync(int id)
        {
            var p = await _uow.ProductRepository.GetByIdAsync(id);
            if (p == null) return GeneralResult.NotFound();
            _uow.ProductRepository.Delete(p);
            await _uow.SaveChangesAsync();
            return GeneralResult.SuccessResult();
        }

        public async Task<GeneralResult<ProductReadDto>> UpdateImageAsync(int id, string imagePath)
        {
            var p = await _uow.ProductRepository.GetByIdAsync(id);
            if (p == null) return GeneralResult<ProductReadDto>.NotFound();
            p.ImagePath = imagePath;
            _uow.ProductRepository.Update(p);
            await _uow.SaveChangesAsync();
            return GeneralResult<ProductReadDto>.SuccessResult(ToDto(p));
        }
    }
}
