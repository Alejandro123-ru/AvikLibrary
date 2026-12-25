using AvikLibrary.Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AvikLibrary.Tests;

public static class TestDbContextHelper
{
    public static AppDbContext CreateInMemoryContext(string databaseName = "TestDb")
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        return new AppDbContext(options);
    }

    public static IConfiguration CreateTestConfiguration()
    {
        var dict = new Dictionary<string, string?>
        {
            {"JWT:Key", "test-secret-key-123456789012345678"},
            {"JWT:Issuer", "TestIssuer"},
            {"JWT:Audience", "TestAudience"},
            {"JWT:AccessTokenExpireMinutes", "300"},
            {"JWT:RefreshTokenExpireDays", "7"},
            {"Fine:PerDay", "10.00"},
        };
        return new ConfigurationBuilder()
            .AddInMemoryCollection(dict!)
            .Build();
    }
}
