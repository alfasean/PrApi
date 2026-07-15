using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using TaskApi.Domain.Entities;
using TaskApi.Domain.Entities.Common;
using TaskApi.Infrastructure;
using ISession = TaskApi.Domain.Auth.Interfaces.ISession;

namespace TaskApi.Api.UnitTests;

public sealed class TestDb
{
    private readonly SqliteConnection _connection;

    public TestDb()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        using var context = NewContext();
        context.Database.EnsureCreated();
    }

    public ApplicationDbContext NewContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;
        return new ApplicationDbContext(options);
    }
}

public static class Caches
{
    public static IMemoryCache New() => new MemoryCache(new MemoryCacheOptions());
}

public class FakeSession : ISession
{
    public FakeSession(string userId = "REQ01", string departmentId = "0117")
    {
        User = new User
        {
            Id = new UserId(userId),
            DepartmentId = new DepartmentId(departmentId),
            Name = "Test User",
            Email = $"{userId}@tob-ins.com"
        };
        IsAuthenticated = true;
    }

    public User User { get; }
    public bool IsAuthenticated { get; }
    public Task WaitForMyInitAsync() => Task.CompletedTask;
}
