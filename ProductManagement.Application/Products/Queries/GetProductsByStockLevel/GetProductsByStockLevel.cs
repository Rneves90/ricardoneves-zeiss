using AutoMapper;
using MediatR;
using ProductManagement.Infrastructure.Interfaces;

namespace ProductManagement.Application.Products.Queries.GetProductsByStockLevel;

public record GetProductsByStockLevelQuery(int StockMin, int StockMax) : IRequest<IEnumerable<GetProductDto>>;

public class GetProductByNameQueryHandler : IRequestHandler<GetProductsByStockLevelQuery, IEnumerable<GetProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductByNameQueryHandler(
        IProductRepository productRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<GetProductDto>> Handle(GetProductsByStockLevelQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetProductsByStockLevelAsync(request.StockMin, request.StockMax);

        if (products == null) return Enumerable.Empty<GetProductDto>();

        var result = _mapper.Map<IEnumerable<GetProductDto>>(products);

        return await Task.FromResult(result);
    }
}