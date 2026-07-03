using FluentValidation;
using ProductManagement.Application.Products.Validations;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Products.Commands.AddToStock;

public class AddToStockRequestDtoValidator : AbstractValidator<AddToStockRequestDto>
{
    private readonly ProductValidationMethods _productValidationMethods;

    public AddToStockRequestDtoValidator(ProductValidationMethods productValidationMethods)
    {
        _productValidationMethods = productValidationMethods;

        RuleFor(x => x.Id)
            .NotNull()
                .WithMessage($"{nameof(Product)} {nameof(AddToStockRequestDto.Id)} is required")
            .GreaterThan(0)
                .WithMessage($"{nameof(Product)} {nameof(AddToStockRequestDto.Id)} must be greater than 0");

        RuleFor(x => x.StockQuantity)
            .GreaterThan(0)
                .WithMessage($"{nameof(AddToStockRequestDto.StockQuantity)} must be greater than 0");
    }
}
