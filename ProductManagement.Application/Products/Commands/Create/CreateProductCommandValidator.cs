using FluentValidation;
using ProductManagement.Domain.Constants;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Products.Commands.Create;

public class CreateProductCommandValidator : AbstractValidator<CreateProductRequestDto>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
                .WithMessage($"{nameof(Product)} {nameof(CreateProductRequestDto.Name)} is required")
            .MaximumLength(ProductConstants.NameMaxLength)
                .WithMessage($"{nameof(Product)} {nameof(CreateProductRequestDto.Name)} must not exceed {ProductConstants.NameMaxLength} characters");

        RuleFor(x => x.Description)
            .NotEmpty()
                .WithMessage($"{nameof(Product)} {nameof(CreateProductRequestDto.Description)} is required")
            .MaximumLength(ProductConstants.DescriptionMaxLength)
                .WithMessage($"{nameof(Product)} {nameof(CreateProductRequestDto.Description)} must not exceed {ProductConstants.DescriptionMaxLength} characters");

        RuleFor(x => x.Price)
            .GreaterThan(0)
                .WithMessage($"{nameof(Product)} {nameof(CreateProductRequestDto.Price)} must be greater than 0");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0)
                .WithMessage($"{nameof(Product)} {nameof(CreateProductRequestDto.StockQuantity)} must be greater than or equal to 0");
    }
}
