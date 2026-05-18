// Responsável por comandar o fluxo de atualização da tarefa,
// incluindo validação da requisição, aplicação de regras de negócio,
// verificações de consistência e persistência.
using Application.Common;
using Application.DTOs;
using Domain.Interfaces;
using Domain.ValueObjects;
using FluentValidation;

namespace Application.UseCases.Tasks;

public sealed class AtualizarTarefaCasoDeUso
{
    private readonly IRepositorioTarefas _repositorioTarefas;
    private readonly IValidator<RequisicaoAtualizarTarefa> _validador;

    public AtualizarTarefaCasoDeUso(IRepositorioTarefas repositorioTarefas, IValidator<RequisicaoAtualizarTarefa> validador)
    {
        _repositorioTarefas = repositorioTarefas;
        _validador = validador;
    }

    public async Task<TarefaDto?> ExecuteAsync(Guid identificador, RequisicaoAtualizarTarefa requisicao, CancellationToken tokenCancelamento = default)
    {
        // Valida o payload da atualização.
        await _validador.ValidateAndThrowAsync(requisicao, tokenCancelamento);

        var titulo = new TituloTarefa(requisicao.Titulo);

        // Garante que a tarefa exista antes de alterar.
        var tarefaExistente = await _repositorioTarefas.ObterPorIdAsync(identificador, tokenCancelamento);
        if (tarefaExistente is null)
        {
            return null;
        }

        if (await _repositorioTarefas.ExistePorTituloAsync(titulo.Value, identificador, tokenCancelamento))
        {
            throw new ArgumentException(ConstantesAplicacao.MensagemTituloDuplicado, nameof(requisicao.Titulo));
        }

        // Converte tokens de entrada para enums de dominio.
        MapeadorEnumTarefa.TryParseStatus(requisicao.Status, out var statusTarefa);
        MapeadorEnumTarefa.TryParsePriority(requisicao.Prioridade, out var prioridadeTarefa);

        tarefaExistente.Atualizar(
            titulo,
            requisicao.Descricao,
            statusTarefa,
            new CategoriaTarefa(requisicao.Categoria),
            prioridadeTarefa,
            requisicao.DataVencimento);

        // Persiste alterações e devolve DTO atualizado.
        await _repositorioTarefas.AtualizarAsync(tarefaExistente, tokenCancelamento);

        return MapeadorDtoTarefa.ToDto(tarefaExistente);
    }
}
