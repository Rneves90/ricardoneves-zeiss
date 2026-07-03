using FluentValidation;
using ProductManagement.Application.Products.Validations;
using ProductManagement.Domain.Constants;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Products.Commands.Update;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductRequestDto>
{
    private readonly ProductValidationMethods _productValidationMethods;

    public UpdateProductCommandValidator(ProductValidationMethods productValidationMethods)
    {
        _productValidationMethods = productValidationMethods;

        RuleFor(x => x.Id)
            .NotNull()
                .WithMessage($"{nameof(Product)} {nameof(UpdateProductRequestDto.Id)} is required")
            .GreaterThan(0)
                .WithMessage($"{nameof(Product)} {nameof(UpdateProductRequestDto.Id)} must be greater than 0");

        RuleFor(x => x.Name)
            .NotEmpty()
                .WithMessage($"{nameof(Product)} {nameof(UpdateProductRequestDto.Name)} is required")
            .MaximumLength(ProductConstants.NameMaxLength)
                .WithMessage($"{nameof(Product)} {nameof(UpdateProductRequestDto.Name)} must not exceed {ProductConstants.NameMaxLength} characters");

        RuleFor(x => x.Description)
            .NotEmpty()
                .WithMessage($"{nameof(Product)} {nameof(UpdateProductRequestDto.Description)} is required")
            .MaximumLength(ProductConstants.DescriptionMaxLength)
                .WithMessage($"{nameof(Product)} {nameof(UpdateProductRequestDto.Description)} must not exceed {ProductConstants.DescriptionMaxLength} characters");

        RuleFor(x => x.Price)
            .GreaterThan(0)
                .WithMessage($"{nameof(Product)} {nameof(UpdateProductRequestDto.Price)} must be greater than 0");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0)
                .WithMessage($"{nameof(Product)} {nameof(UpdateProductRequestDto.StockQuantity)} must be greater than or equal to 0");
    }
}
