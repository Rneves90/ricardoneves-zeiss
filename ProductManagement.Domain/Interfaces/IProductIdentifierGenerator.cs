namespace ProductManagement.Domain.Interfaces;

public interface IProductIdentifierGenerator
{
    Task<string> GenerateNextIdentifierAsync(CancellationToken cancellationToken);
}
