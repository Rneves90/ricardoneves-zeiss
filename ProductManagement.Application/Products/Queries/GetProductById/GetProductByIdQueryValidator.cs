using FluentValidation;
using ProductManagement.Application.Products.Validations;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Products.Queries.GetProductById;

public class GetProductByIdQueryValidator : AbstractValidator<GetProductByIdQuery>
{
    private readonly ProductValidationMethods _productValidationMethods;

    public GetProductByIdQueryValidator(ProductValidationMethods productValidationMethods)
    {
        _productValidationMethods = productValidationMethods;

        RuleFor(x => x.Id)
            .NotNull()
                .WithMessage($"{nameof(Product)} {nameof(GetProductByIdQuery.Id)} is required")
            .GreaterThan(0)
                .WithMessage($"{nameof(Product)} {nameof(GetProductByIdQuery.Id)} must be greater than 0");
    }
}
