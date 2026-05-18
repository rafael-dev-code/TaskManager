// Implementação concreta do repositório de tarefas utilizando EF Core, responsável 
// por operações de consulta com paginação, filtros dinâmicos, verificação de existência e 
// persistência de tarefas no banco de dados.
using Domain.Entities;
using Domain.Interfaces;
using Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using DomainStatusTarefa = Domain.Enums.StatusTarefa;
using DomainPrioridadeTarefa = Domain.Enums.PrioridadeTarefa;

namespace Infra.Repositories;

public sealed class RepositorioTarefas : IRepositorioTarefas
{
    private readonly ContextoBancoTarefas _contextoBanco;

    public RepositorioTarefas(ContextoBancoTarefas contextoBanco)
    {
        _contextoBanco = contextoBanco;
    }

    public async Task<ResultadoConsultaPaginada<ItemTarefa>> ListarAsync(
        DomainStatusTarefa? statusTarefa,
        string? categoria,
        string? busca,
        int pagina,
        int tamanhoPagina,
        CancellationToken tokenCancelamento = default)
    {
        // Evita pagina/tamanho invalidos e mantem comportamento previsivel.
        var paginaNormalizada = pagina < 1 ? 1 : pagina;
        var tamanhoPaginaNormalizado = tamanhoPagina < 1 ? 10 : tamanhoPagina;

        IQueryable<ItemTarefa> query = _contextoBanco.Tarefas.AsNoTracking();

        if (statusTarefa.HasValue)
        {
            query = query.Where(x => x.Status == statusTarefa.Value);
        }

        if (!string.IsNullOrWhiteSpace(categoria))
        {
            // Filtro case-insensitive para manter UX simples no cliente.
            var categoriaNormalizada = categoria.Trim().ToLowerInvariant();
            query = query.Where(x => x.Categoria.ToLower() == categoriaNormalizada);
        }

        if (!string.IsNullOrWhiteSpace(busca))
        {
            // Busca textual simples por titulo, sem full-text index.
            var buscaNormalizada = busca.Trim().ToLowerInvariant();
            query = query.Where(x => x.Titulo.ToLower().Contains(buscaNormalizada));
        }

        var totalRegistros = await query.CountAsync(tokenCancelamento);

        var itens = await query
            .OrderBy(x => x.Prioridade == DomainPrioridadeTarefa.High ? 0
                : x.Prioridade == DomainPrioridadeTarefa.Medium ? 1
                : 2)
            .ThenBy(x => x.DataVencimento)
            .ThenByDescending(x => x.CriadoEm)
            .Skip((paginaNormalizada - 1) * tamanhoPaginaNormalizado)
            .Take(tamanhoPaginaNormalizado)
            .ToListAsync(tokenCancelamento);

        return new ResultadoConsultaPaginada<ItemTarefa>
        {
            Itens = itens,
            Pagina = paginaNormalizada,
            TamanhoPagina = tamanhoPaginaNormalizado,
            Total = totalRegistros
        };
    }

    public Task<ItemTarefa?> ObterPorIdAsync(Guid identificador, CancellationToken tokenCancelamento = default)
    {
        return _contextoBanco.Tarefas
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == identificador, tokenCancelamento);
    }

    public Task<bool> ExistePorTituloAsync(string titulo, Guid? excluirIdentificador = null, CancellationToken tokenCancelamento = default)
    {
        var tituloNormalizado = (titulo ?? string.Empty).Trim().ToLowerInvariant();

        IQueryable<ItemTarefa> query = _contextoBanco.Tarefas.AsNoTracking();

        if (excluirIdentificador.HasValue)
        {
            query = query.Where(x => x.Id != excluirIdentificador.Value);
        }

        return query.AnyAsync(x => x.Titulo.ToLower() == tituloNormalizado, tokenCancelamento);
    }

    public async Task AdicionarAsync(ItemTarefa tarefa, CancellationToken tokenCancelamento = default)
    {
        await _contextoBanco.Tarefas.AddAsync(tarefa, tokenCancelamento);
        await _contextoBanco.SaveChangesAsync(tokenCancelamento);
    }

    public async Task AtualizarAsync(ItemTarefa tarefa, CancellationToken tokenCancelamento = default)
    {
        _contextoBanco.Tarefas.Update(tarefa);
        await _contextoBanco.SaveChangesAsync(tokenCancelamento);
    }

    public async Task ExcluirAsync(Guid identificador, CancellationToken tokenCancelamento = default)
    {
        var tarefaExistente = await _contextoBanco.Tarefas.FirstOrDefaultAsync(x => x.Id == identificador, tokenCancelamento);
        if (tarefaExistente is null)
        {
            return;
        }

        _contextoBanco.Tarefas.Remove(tarefaExistente);
        await _contextoBanco.SaveChangesAsync(tokenCancelamento);
    }
}

