using ECommerceAPI.Common;
using ECommerceAPI.DAL;
using FluentValidation;

namespace ECommerceAPI.BLL
{
    public interface ICategoryManager
    {
        Task<GeneralResult<IEnumerable<CategoryReadDto>>> GetAllAsync();
        Task<GeneralResult<CategoryReadDto>> GetByIdAsync(int id);
        Task<GeneralResult<CategoryReadDto>> CreateAsync(CategoryCreateDto dto);
        Task<GeneralResult<CategoryReadDto>> UpdateAsync(CategoryEditDto dto);
        Task<GeneralResult> DeleteAsync(int id);
        Task<GeneralResult<CategoryReadDto>> UpdateImageAsync(int id, string imagePath);
    }

    public class CategoryManager : ICategoryManager
    {
        private readonly IUnitOfWork _uow;
        private readonly IValidator<CategoryCreateDto> _createValidator;
        private readonly IValidator<CategoryEditDto> _editValidator;

        public CategoryManager(IUnitOfWork uow, IValidator<CategoryCreateDto> createValidator, IValidator<CategoryEditDto> editValidator)
        {
            _uow = uow;
            _createValidator = createValidator;
            _editValidator = editValidator;
        }

        private static CategoryReadDto ToDto(Category c) => new()
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            ImagePath = c.ImagePath
        };

        public async Task<GeneralResult<IEnumerable<CategoryReadDto>>> GetAllAsync()
        {
            var cats = await _uow.CategoryRepository.GetAllAsync();
            return GeneralResult<IEnumerable<CategoryReadDto>>.SuccessResult(cats.Select(ToDto));
        }

        public async Task<GeneralResult<CategoryReadDto>> GetByIdAsync(int id)
        {
            var cat = await _uow.CategoryRepository.GetByIdAsync(id);
            if (cat == null) return GeneralResult<CategoryReadDto>.NotFound();
            return GeneralResult<CategoryReadDto>.SuccessResult(ToDto(cat));
        }

        public async Task<GeneralResult<CategoryReadDto>> CreateAsync(CategoryCreateDto dto)
        {
            var v = await _createValidator.ValidateAsync(dto);
            if (!v.IsValid)
                return GeneralResult<CategoryReadDto>.Fail(v.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => new Errors { Code = e.ErrorCode, Description = e.ErrorMessage }).ToList()));

            var cat = new Category { Name = dto.Name, Description = dto.Description };
            _uow.CategoryRepository.Insert(cat);
            await _uow.SaveChangesAsync();
            return GeneralResult<CategoryReadDto>.SuccessResult(ToDto(cat));
        }

        public async Task<GeneralResult<CategoryReadDto>> UpdateAsync(CategoryEditDto dto)
        {
            var v = await _editValidator.ValidateAsync(dto);
            if (!v.IsValid)
                return GeneralResult<CategoryReadDto>.Fail(v.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => new Errors { Code = e.ErrorCode, Description = e.ErrorMessage }).ToList()));

            var cat = await _uow.CategoryRepository.GetByIdAsync(dto.Id);
            if (cat == null) return GeneralResult<CategoryReadDto>.NotFound();

            cat.Name = dto.Name;
            cat.Description = dto.Description;
            _uow.CategoryRepository.Update(cat);
            await _uow.SaveChangesAsync();
            return GeneralResult<CategoryReadDto>.SuccessResult(ToDto(cat));
        }

        public async Task<GeneralResult> DeleteAsync(int id)
        {
            var cat = await _uow.CategoryRepository.GetByIdAsync(id);
            if (cat == null) return GeneralResult.NotFound();
            _uow.CategoryRepository.Delete(cat);
            await _uow.SaveChangesAsync();
            return GeneralResult.SuccessResult();
        }

        public async Task<GeneralResult<CategoryReadDto>> UpdateImageAsync(int id, string imagePath)
        {
            var cat = await _uow.CategoryRepository.GetByIdAsync(id);
            if (cat == null) return GeneralResult<CategoryReadDto>.NotFound();
            cat.ImagePath = imagePath;
            _uow.CategoryRepository.Update(cat);
            await _uow.SaveChangesAsync();
            return GeneralResult<CategoryReadDto>.SuccessResult(ToDto(cat));
        }
    }
}
