using FluentValidation;
using ProductManagement.Application.Products.Validations;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Products.Commands.DecrementStock;

public class DecrementStockRequestDtoValidator : AbstractValidator<DecrementStockRequestDto>
{
    private readonly ProductValidationMethods _productValidationMethods;

    public DecrementStockRequestDtoValidator(ProductValidationMethods productValidationMethods)
    {
        _productValidationMethods = productValidationMethods;

        RuleFor(x => x.Id)
            .NotNull()
                .WithMessage($"{nameof(Product)} {nameof(DecrementStockRequestDto.Id)} is required");

        RuleFor(x => x.StockQuantity)
            .GreaterThan(0)
                .WithMessage($"{nameof(DecrementStockRequestDto.StockQuantity)} must be greater than 0");
    }
}
