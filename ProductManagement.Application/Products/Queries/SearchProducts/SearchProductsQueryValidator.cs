using FluentValidation;

namespace ProductManagement.Application.Products.Queries.SearchProducts;

public class SearchProductsQueryValidator : AbstractValidator<SearchProductsQuery>
{
    public SearchProductsQueryValidator()
    {
        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.Name) || !string.IsNullOrWhiteSpace(x.ProductIdentifier))
            .WithMessage($"At least one search criteria must be provided: {nameof(SearchProductsQuery.Name)} or {nameof(SearchProductsQuery.ProductIdentifier)}");
    }
}
