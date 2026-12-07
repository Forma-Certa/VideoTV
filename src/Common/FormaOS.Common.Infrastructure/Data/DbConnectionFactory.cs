namespace FormaOS.Common.Infrastructure.Data;
internal sealed class DbConnectionFactory(NpgsqlDataSource data) : IDbConnectionFactory
{
    public async ValueTask<DbConnection> OpenConnectionAsync() => await data.OpenConnectionAsync();
}
