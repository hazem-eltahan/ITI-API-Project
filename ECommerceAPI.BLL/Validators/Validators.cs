using ECommerceAPI.DAL;
using FluentValidation;

namespace ECommerceAPI.BLL
{
    /*------------------------------------------------------------------*/
    public class CategoryCreateDtoValidator : AbstractValidator<CategoryCreateDto>
    {
        public CategoryCreateDtoValidator()
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Name is required.").WithErrorCode("ERR-01")
                .MinimumLength(2).WithMessage("Name must be at least 2 characters.").WithErrorCode("ERR-02")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters.").WithErrorCode("ERR-03");
        }
    }

    public class CategoryEditDtoValidator : AbstractValidator<CategoryEditDto>
    {
        public CategoryEditDtoValidator()
        {
            RuleFor(c => c.Id).GreaterThan(0).WithMessage("Invalid Id.").WithErrorCode("ERR-01");
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Name is required.").WithErrorCode("ERR-02")
                .MinimumLength(2).WithMessage("Name must be at least 2 characters.").WithErrorCode("ERR-03")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters.").WithErrorCode("ERR-04");
        }
    }
    /*------------------------------------------------------------------*/
    public class ProductCreateDtoValidator : AbstractValidator<ProductCreateDto>
    {
        public ProductCreateDtoValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Name is required.").WithErrorCode("ERR-01")
                .MaximumLength(200).WithMessage("Name must not exceed 200 characters.").WithErrorCode("ERR-02");
            RuleFor(p => p.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0.").WithErrorCode("ERR-03");
            RuleFor(p => p.Stock)
                .GreaterThanOrEqualTo(0).WithMessage("Stock cannot be negative.").WithErrorCode("ERR-04");
            RuleFor(p => p.CategoryId)
                .GreaterThan(0).WithMessage("CategoryId is required.").WithErrorCode("ERR-05");
        }
    }

    public class ProductEditDtoValidator : AbstractValidator<ProductEditDto>
    {
        public ProductEditDtoValidator()
        {
            RuleFor(p => p.Id).GreaterThan(0).WithMessage("Invalid Id.").WithErrorCode("ERR-01");
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Name is required.").WithErrorCode("ERR-02")
                .MaximumLength(200).WithMessage("Name must not exceed 200 characters.").WithErrorCode("ERR-03");
            RuleFor(p => p.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0.").WithErrorCode("ERR-04");
            RuleFor(p => p.Stock)
                .GreaterThanOrEqualTo(0).WithMessage("Stock cannot be negative.").WithErrorCode("ERR-05");
            RuleFor(p => p.CategoryId)
                .GreaterThan(0).WithMessage("CategoryId is required.").WithErrorCode("ERR-06");
        }
    }
    /*------------------------------------------------------------------*/
    public class AddToCartDtoValidator : AbstractValidator<AddToCartDto>
    {
        public AddToCartDtoValidator()
        {
            RuleFor(c => c.ProductId).GreaterThan(0).WithMessage("ProductId is required.").WithErrorCode("ERR-01");
            RuleFor(c => c.Quantity).GreaterThan(0).WithMessage("Quantity must be at least 1.").WithErrorCode("ERR-02");
        }
    }

    public class UpdateCartItemDtoValidator : AbstractValidator<UpdateCartItemDto>
    {
        public UpdateCartItemDtoValidator()
        {
            RuleFor(c => c.ProductId).GreaterThan(0).WithMessage("ProductId is required.").WithErrorCode("ERR-01");
            RuleFor(c => c.Quantity).GreaterThan(0).WithMessage("Quantity must be at least 1.").WithErrorCode("ERR-02");
        }
    }
    /*------------------------------------------------------------------*/
}
