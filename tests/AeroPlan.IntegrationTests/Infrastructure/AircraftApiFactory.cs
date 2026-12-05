using AeroPlan.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AeroPlan.IntegrationTests.Infrastructure
{
    public class AircraftApiFactory
        : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(
            IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
        }

        public async Task InitializeDatabaseAsync()
        {
            using var scope = Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AeroPlanDbContext>();

            var connection = new SqlConnectionStringBuilder(
                context.Database.GetDbConnection().ConnectionString);

            // Prevent integration tests from accidentally
            // modifying the development database.
            if (!string.Equals(
                    connection.InitialCatalog,
                    "AeroPlan_Test",
                    StringComparison.OrdinalIgnoreCase)
                || !string.Equals(
                    connection.DataSource,
                    @"(localdb)\AeroPlan",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Integration tests must use the dedicated " +
                    "AeroPlan_Test LocalDB database.");
            }

            await context.Database.MigrateAsync();
        }
    }
}