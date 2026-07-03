using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ProductManagement.Domain.Interfaces;
using ProductManagement.Infrastructure.Data;

namespace ProductManagement.Infrastructure.Services;

public class ProductIdentifierGenerator : IProductIdentifierGenerator
{
    private readonly ApplicationDbContext _context;

    public ProductIdentifierGenerator(ApplicationDbContext context)
    {
        _context = context;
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
                throw new InvalidOperationException("Failed to generate a sequence value.");
            }

            int nextValue = Convert.ToInt32(result);

            return nextValue.ToString("D6");
        }
        finally
        {
            await _context.Database.CloseConnectionAsync();
        }
    }
}
