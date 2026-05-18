// Responsável por recuperar a tarefa pelo id,
// delegando a consulta ao repositório e convertendo a entidade
// de domínio em DTO para retorno.
using Application.Common;
using Application.DTOs;
using Domain.Interfaces;

namespace Application.UseCases.Tasks;

public sealed class ObterTarefaPorIdCasoDeUso
{
    private readonly IRepositorioTarefas _repositorioTarefas;

    public ObterTarefaPorIdCasoDeUso(IRepositorioTarefas repositorioTarefas)
    {
        _repositorioTarefas = repositorioTarefas;
    }

    public async Task<TarefaDto?> ExecuteAsync(Guid identificador, CancellationToken tokenCancelamento = default)
    {
        // Busca no repositório e converte para DTO quando encontrado.
        var tarefa = await _repositorioTarefas.ObterPorIdAsync(identificador, tokenCancelamento);
        return tarefa is null ? null : MapeadorDtoTarefa.ToDto(tarefa);
    }
}