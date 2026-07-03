using AutoMapper;
using MediatR;
using ProductManagement.Infrastructure.Interfaces;

namespace ProductManagement.Application.Products.Queries.SearchProducts;

public record SearchProductsQuery(string? Name, string? ProductIdentifier) : IRequest<IEnumerable<GetProductDto>>;

public class SearchProductsQueryHandler : IRequestHandler<SearchProductsQuery, IEnumerable<GetProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public SearchProductsQueryHandler(
        IProductRepository productRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<GetProductDto>> Handle(SearchProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.SearchProductsAsync(request.Name, request.ProductIdentifier);

        if (products == null) return Enumerable.Empty<GetProductDto>();

        var result = _mapper.Map<IEnumerable<GetProductDto>>(products);

        return await Task.FromResult(result);
    }
}
