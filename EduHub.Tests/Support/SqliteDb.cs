using EduHub.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Tests.Support;

public static class SqliteDb
{
    public static async Task<EduHubDbContext> CreateAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<EduHubDbContext>()
            .UseSqlite(connection)
            .Options;
        var db = new EduHubDbContext(options);
        await db.Database.EnsureCreatedAsync();
        return db;
    }
}
