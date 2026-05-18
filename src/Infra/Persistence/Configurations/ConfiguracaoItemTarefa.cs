// Configuração do mapeamento da entidade ItemTarefa para o banco de dados 
// utilizando EF Core, definindo tabela, propriedades, constraints e índices.
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infra.Persistence.Configurations;

internal sealed class ConfiguracaoItemTarefa : IEntityTypeConfiguration<ItemTarefa>
{
    public void Configure(EntityTypeBuilder<ItemTarefa> builder)
    {
        builder.ToTable("Tarefas");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Titulo)
            .HasColumnName("Titulo")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.Descricao)
            .HasColumnName("Descricao")
            .HasMaxLength(2000);

        builder.Property(x => x.Status)
            .HasColumnName("Status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Categoria)
            .HasColumnName("Categoria")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(x => x.Prioridade)
            .HasColumnName("Prioridade")
            .HasConversion<string>()
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.DataVencimento)
            .HasColumnName("DataVencimento")
            .IsRequired();

        builder.Property(x => x.CriadoEm)
            .HasColumnName("CriadoEm")
            .IsRequired();

        builder.HasIndex(x => x.Titulo)
            .HasDatabaseName("IX_Tarefas_Titulo");

        builder.HasIndex(x => x.Categoria)
            .HasDatabaseName("IX_Tarefas_Categoria");

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_Tarefas_Status");
    }
}

