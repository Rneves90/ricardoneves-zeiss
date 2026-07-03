using FluentValidation;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Products.Queries.GetProductsByName;

public class GetProductsByNameQueryValidator : AbstractValidator<GetProductsByNameQuery>
{
    public GetProductsByNameQueryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
                .WithMessage($"{nameof(Product)} {nameof(GetProductsByNameQuery.Name)} must be provided");
    }
}
