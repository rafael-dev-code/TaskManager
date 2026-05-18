// Fábrica de contexto do EF Core utilizada em tempo de design para criação e configuração 
// do DbContext durante a execução de migrations e ferramentas de CLI.
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infra.Persistence;

public sealed class FabricaContextoBancoTarefas : IDesignTimeDbContextFactory<ContextoBancoTarefas>
{
    public ContextoBancoTarefas CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ContextoBancoTarefas>();
        optionsBuilder.UseSqlite("Data Source=taskmanager.db");

        return new ContextoBancoTarefas(optionsBuilder.Options);
    }
}