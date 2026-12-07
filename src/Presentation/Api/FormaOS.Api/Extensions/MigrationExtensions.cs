using FormaOS.Common.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FormaOS.Api.Extensions;

internal static class MigrationExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();
        IServiceProvider serviceProvider = scope.ServiceProvider;
        IEnumerable<Type> dbContextTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .Where(t => typeof(DbContext).IsAssignableFrom(t) && !t.IsAbstract && typeof(IMigration).IsAssignableFrom(t));

        foreach (Type dbContextType in dbContextTypes)
        {
            if (serviceProvider.GetService(dbContextType) is DbContext context)
            {
                context.Database.Migrate();
            }
        }

    }
}
