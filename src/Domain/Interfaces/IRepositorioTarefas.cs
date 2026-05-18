// Responsável por operações de acesso e persistência de tarefas no domínio, 
// incluindo consulta paginada, busca, verificação de existência e operações CRUD.
using Domain.Entities;
using DomainStatusTarefa = Domain.Enums.StatusTarefa;

namespace Domain.Interfaces;

public interface IRepositorioTarefas
{
    Task<ResultadoConsultaPaginada<ItemTarefa>> ListarAsync(
        DomainStatusTarefa? statusTarefa,
        string? categoria,
        string? busca,
        int pagina,
        int tamanhoPagina,
        CancellationToken tokenCancelamento = default);

    Task<ItemTarefa?> ObterPorIdAsync(Guid identificador, CancellationToken tokenCancelamento = default);
    Task<bool> ExistePorTituloAsync(string titulo, Guid? excluirIdentificador = null, CancellationToken tokenCancelamento = default);
    Task AdicionarAsync(ItemTarefa tarefa, CancellationToken tokenCancelamento = default);
    Task AtualizarAsync(ItemTarefa tarefa, CancellationToken tokenCancelamento = default);
    Task ExcluirAsync(Guid identificador, CancellationToken tokenCancelamento = default);
}