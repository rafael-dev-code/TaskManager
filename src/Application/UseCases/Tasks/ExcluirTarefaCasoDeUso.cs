// Responsável por orquestrar o fluxo de exclusão da tarefa,
// garantindo previamente a existência do registro antes da remoção.
using Domain.Interfaces;

namespace Application.UseCases.Tasks;

public sealed class ExcluirTarefaCasoDeUso
{
    private readonly IRepositorioTarefas _repositorioTarefas;

    public ExcluirTarefaCasoDeUso(IRepositorioTarefas repositorioTarefas)
    {
        _repositorioTarefas = repositorioTarefas;
    }

    public async Task<bool> ExecuteAsync(Guid identificador, CancellationToken tokenCancelamento = default)
    {
        // Confirma existência da tarefa para evitar operação desnecessária.
        var tarefaExistente = await _repositorioTarefas.ObterPorIdAsync(identificador, tokenCancelamento);
        if (tarefaExistente is null)
        {
            return false;
        }

        // Exclui no repositório e sinaliza sucesso para o controller.
        await _repositorioTarefas.ExcluirAsync(identificador, tokenCancelamento);
        return true;
    }
}