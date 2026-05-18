// Implementação do repositório de categorias responsável por acessar o banco de dados 
// através do EF Core e retornar a lista distinta e ordenada de categorias 
// utilizadas nas tarefas, sem rastreamento de entidades.
using Domain.Interfaces;
using Infra.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories;

public sealed class RepositorioCategorias : IRepositorioCategorias
{
    private readonly ContextoBancoTarefas _contextoBanco;

    public RepositorioCategorias(ContextoBancoTarefas contextoBanco)
    {
        _contextoBanco = contextoBanco;
    }

    public async Task<IReadOnlyCollection<string>> ListarAsync(CancellationToken tokenCancelamento = default)
    {
        return await _contextoBanco.Tarefas
            .AsNoTracking()
            .Select(x => x.Categoria)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync(tokenCancelamento);
    }
}