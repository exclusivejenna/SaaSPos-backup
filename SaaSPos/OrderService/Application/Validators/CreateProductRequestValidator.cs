using FluentValidation;


using ProductService.ProductService.Application.DTOs;

namespace ProductService.Application.Validators;

    public sealed class CreateProductRequestValidator
        : AbstractValidator<CreateProductRequest>
    {
        public CreateProductRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(1000);

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0)
                .LessThanOrEqualTo(999999999);

            RuleFor(x => x.StockKeepingUnit)
                .NotEmpty()
                .MaximumLength(100);
        }
    }

