// Contexto do EF Core responsável por configurar a conexão com o banco de dados e 
// mapear as entidades do domínio para persistência, aplicando automaticamente as 
// configurações definidas no assembly.
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infra.Persistence;

public sealed class ContextoBancoTarefas : DbContext
{
    public ContextoBancoTarefas(DbContextOptions<ContextoBancoTarefas> options)
        : base(options)
    {
    }

    public DbSet<ItemTarefa> Tarefas => Set<ItemTarefa>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContextoBancoTarefas).Assembly);
    }
}