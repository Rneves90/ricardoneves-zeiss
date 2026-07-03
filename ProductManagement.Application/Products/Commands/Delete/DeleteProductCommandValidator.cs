using FluentValidation;
using ProductManagement.Application.Products.Validations;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Products.Commands.Delete;

public class DeleteProductCommandValidator : AbstractValidator<DeleteProductCommand>
{
    private readonly ProductValidationMethods _productValidationMethods;

    public DeleteProductCommandValidator(ProductValidationMethods productValidationMethods)
    {
        _productValidationMethods = productValidationMethods;

        RuleFor(x => x.Id)
            .NotNull()
                .WithMessage($"{nameof(Product)} {nameof(DeleteProductCommand.Id)} is required")
            .GreaterThan(0)
                .WithMessage($"{nameof(Product)} {nameof(DeleteProductCommand.Id)} must be greater than 0");
    }
}
