using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FormaOs.Modulo.VideoTV.Domain.Grupos;

namespace FormaOS.Modulo.VideoTV.Infrastructure.Grupos;
internal sealed class GrupoMapa : IEntityTypeConfiguration<Grupo>
{
    public void Configure(EntityTypeBuilder<Grupo> builder)
    {
        builder.HasKey(g => g.Nome);
        builder.Property(g => g.Nome)
            .IsRequired()
            .HasMaxLength(20);
        builder.Property(g => g.VideoId)
             .HasMaxLength(20);



    }
}
