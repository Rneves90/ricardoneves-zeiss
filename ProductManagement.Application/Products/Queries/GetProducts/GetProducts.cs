using AutoMapper;
using MediatR;
using ProductManagement.Domain.Entities;
using ProductManagement.Infrastructure.Interfaces;

namespace ProductManagement.Application.Products.Queries.GetProducts;

public record GetProductsQuery : IRequest<IEnumerable<GetProductDto>>;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, IEnumerable<GetProductDto>>
{
    private readonly IRepository<Product> _repository;
    private readonly IMapper _mapper;

    public GetProductsQueryHandler(
        IRepository<Product> repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<GetProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _repository.GetAllAsync(cancellationToken);

        if (products == null) return Enumerable.Empty<GetProductDto>();

        var result = _mapper.Map<IEnumerable<GetProductDto>>(products);

        return await Task.FromResult(result);
    }
}
