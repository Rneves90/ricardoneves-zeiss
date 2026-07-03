using AutoMapper;
using MediatR;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Exceptions;
using ProductManagement.Infrastructure.Interfaces;

namespace ProductManagement.Application.Products.Commands.Update;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductRequestDto, bool>
{
    private readonly IRepository<Product> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateProductCommandHandler(
        IRepository<Product> repository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<bool> Handle(UpdateProductRequestDto request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);
        
        if (product == null)
        {
            throw new NotFoundException($"{nameof(Product)} with {nameof(Product.Id)} {request.Id} does not exist.");
        }

        _mapper.Map(request, product);

        _repository.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await Task.FromResult(true);
    }
}
