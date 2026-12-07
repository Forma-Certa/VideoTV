using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FormaOs.Modulo.VideoTV.Domain.Videos;

namespace FormaOS.Modulo.VideoTV.Infrastructure.Videos;
internal sealed class VideoFileMapa : IEntityTypeConfiguration<VideoFile>
{


    public void Configure(EntityTypeBuilder<VideoFile> builder)
    {
        builder.HasKey(v => v.Id);
        builder.Property(v => v.NomeArquivo)
            .IsRequired()
            .HasMaxLength(30);
        builder.Property(v => v.CaminhoRelativo)
            .IsRequired()
            .HasMaxLength(150);
        builder.Property(v => v.Tamanho)
            .HasColumnType("bigint");
        builder.Property(v => v.Tipo)
           .HasMaxLength(3);

        builder.Property(v => v.DataCriacao);
        builder.HasMany(g => g.Grupos)
           .WithOne(v => v.EmExecucao)
           .HasForeignKey(e => e.VideoId);

    }
}
