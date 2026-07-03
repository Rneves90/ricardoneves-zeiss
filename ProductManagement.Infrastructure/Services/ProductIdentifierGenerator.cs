using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using ProductManagement.Domain.Interfaces;
using ProductManagement.Infrastructure.Data;

namespace ProductManagement.Infrastructure.Services;

public class ProductIdentifierGenerator : IProductIdentifierGenerator
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProductIdentifierGenerator> _logger;


    public ProductIdentifierGenerator(
        ApplicationDbContext context,
        ILogger<ProductIdentifierGenerator> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<string> GenerateNextIdentifierAsync(CancellationToken cancellationToken)
    {
        DbConnection connection = _context.Database.GetDbConnection();
        DbTransaction? currentTransaction = _context.Database.CurrentTransaction?.GetDbTransaction();

        if (connection.State != System.Data.ConnectionState.Open)
        {
            await connection.OpenAsync(cancellationToken);
        }

        using DbCommand command = connection.CreateCommand();

        command.CommandText = "SELECT NEXT VALUE FOR ProductIdentifierSequence";
        command.CommandType = CommandType.Text;
        command.Transaction = currentTransaction;

        await _context.Database.OpenConnectionAsync(cancellationToken);

        try
        {
            var result = await command.ExecuteScalarAsync(cancellationToken);

            if (result == null || result == DBNull.Value)
            {
                _logger.LogWarning("Product identifier generation failed");
                throw new InvalidOperationException("Failed to generate a sequence value.");
            }

            int nextValue = Convert.ToInt32(result);
            string formattedIdentifier = nextValue.ToString("D6");

            _logger.LogInformation("New product identifier generated: {Identifier}", formattedIdentifier);

            return formattedIdentifier;
        }
        finally
        {
            await _context.Database.CloseConnectionAsync();
        }
    }
}
