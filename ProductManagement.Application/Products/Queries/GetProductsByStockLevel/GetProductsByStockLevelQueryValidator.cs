using FluentValidation;

namespace ProductManagement.Application.Products.Queries.GetProductsByStockLevel;

public class GetProductsByStockLevelQueryValidator : AbstractValidator<GetProductsByStockLevelQuery>
{
    public GetProductsByStockLevelQueryValidator()
    {
        RuleFor(x => x.StockMin)
            .GreaterThanOrEqualTo(0)
                .WithMessage($"{nameof(GetProductsByStockLevelQuery.StockMin)} must be greater than or equal to 0");

        RuleFor(x => x.StockMax)
            .GreaterThanOrEqualTo(0)
                .WithMessage($"{nameof(GetProductsByStockLevelQuery.StockMax)} must be greater than or equal to 0");
    }
}