using AeroPlan.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AeroPlan.IntegrationTests.Infrastructure
{

    public class AircraftApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
        }

        public async Task InitializeDatabaseAsync()
        {
            using var scope = Services.CreateScope();
            var context = scope.ServiceProvider
                .GetRequiredService<AeroPlanDbContext>();
            var connectionString = context.Database
                .GetDbConnection()
                .ConnectionString;
            var connection = new SqlConnectionStringBuilder(connectionString);

            bool isCorrectDatabase = string.Equals(
                connection.InitialCatalog,
                "AeroPlan_Test",
                StringComparison.OrdinalIgnoreCase
            );

            bool isCorrectServer = string.Equals(
                connection.DataSource,
                @"(localdb)\AeroPlan",
                StringComparison.OrdinalIgnoreCase
            );

            if(!isCorrectDatabase || !isCorrectServer)
            {
                throw new InvalidOperationException("Integration tests must use the AeroPlan_Test database.");
            }

            await context.Database.MigrateAsync();
        }
    }
}