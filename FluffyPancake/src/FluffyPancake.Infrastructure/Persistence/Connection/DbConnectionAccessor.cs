using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace FluffyPancake.Infrastructure.Persistence;

public class DbConnectionAccessor(AppDbContext context)
{
    public async Task<DbConnection> OpenConnectionAsync(CancellationToken ct = default)
    {
        var connection = context.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(ct);
        return connection;
    }

    public DbTransaction? CurrentTransaction => context.Database.CurrentTransaction?.GetDbTransaction();
}