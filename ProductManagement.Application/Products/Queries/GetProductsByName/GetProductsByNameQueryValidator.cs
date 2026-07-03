using FluentValidation;

namespace ProductManagement.Application.Products.Queries.GetProductsByName;

public class GetProductsByNameQueryValidator : AbstractValidator<GetProductsByNameQuery>
{
    public GetProductsByNameQueryValidator()
    {
        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.Name) || !string.IsNullOrWhiteSpace(x.ProductIdentifier))
            .WithMessage($"At least one search criteria must be provided: {nameof(GetProductsByNameQuery.Name)} or {nameof(GetProductsByNameQuery.ProductIdentifier)}");
    }
}
