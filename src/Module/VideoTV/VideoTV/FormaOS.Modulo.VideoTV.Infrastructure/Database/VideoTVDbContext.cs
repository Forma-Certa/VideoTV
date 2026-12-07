
using FormaOs.Modulo.VideoTV.Domain.Grupos;
using FormaOs.Modulo.VideoTV.Domain.Videos;
using FormaOS.Common.Infrastructure.Data;
using FormaOS.Modulo.VideoTV.Infrastructure.Grupos;
using FormaOS.Modulo.VideoTV.Infrastructure.Videos;


namespace FormaOS.Modulo.VideoTV.Infrastructure.Database;
public sealed class VideoTVDbContext : DbContext, IUnitOfWork, IMigration
{
    public DbSet<Grupo> Grupos { get; set; }
    public DbSet<VideoFile> Videos { get; set; }
    public VideoTVDbContext(DbContextOptions<VideoTVDbContext> options) : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.VideoTV);
        modelBuilder.ApplyConfiguration(new GrupoMapa());
        modelBuilder.ApplyConfiguration(new VideoFileMapa());
        modelBuilder.ApplyConfiguration(new OutboxMessageMapa());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerMapa());
        modelBuilder.ApplyConfiguration(new InboxMessageMapa());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerMapa());

    }

}
