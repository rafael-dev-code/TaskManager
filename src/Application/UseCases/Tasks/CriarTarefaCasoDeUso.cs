// Responsável por comandar o fluxo de criação da tarefa,
// incluindo validação da requisição, aplicação de regras de negócio,
// construção da entidade de domínio com uso de Value Objects e persistência via repositório.
using Application.Common;
using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;
using Domain.ValueObjects;
using FluentValidation;

namespace Application.UseCases.Tasks;

public sealed class CriarTarefaCasoDeUso
{
    private readonly IRepositorioTarefas _repositorioTarefas;
    private readonly IValidator<RequisicaoCriarTarefa> _validador;

    public CriarTarefaCasoDeUso(IRepositorioTarefas repositorioTarefas, IValidator<RequisicaoCriarTarefa> validador)
    {
        _repositorioTarefas = repositorioTarefas;
        _validador = validador;
    }

    public async Task<TarefaDto> ExecuteAsync(RequisicaoCriarTarefa requisicao, CancellationToken tokenCancelamento = default)
    {
        // Valida o payload de entrada antes de aplicar regras de negócio.
        await _validador.ValidateAndThrowAsync(requisicao, tokenCancelamento);

        var titulo = new TituloTarefa(requisicao.Titulo);

        if (await _repositorioTarefas.ExistePorTituloAsync(titulo.Value, null, tokenCancelamento))
        {
            throw new ArgumentException(ConstantesAplicacao.MensagemTituloDuplicado, nameof(requisicao.Titulo));
        }

        // Converte tokens de contrato para enums de domínio.
        MapeadorEnumTarefa.TryParseStatus(requisicao.Status, out var statusTarefa);
        MapeadorEnumTarefa.TryParsePriority(requisicao.Prioridade, out var prioridadeTarefa);

        // Cria a entidade de domínio com value objects.
        var tarefa = ItemTarefa.Criar(
            titulo,
            requisicao.Descricao,
            statusTarefa,
            new CategoriaTarefa(requisicao.Categoria),
            prioridadeTarefa,
            requisicao.DataVencimento);

        // Persiste e retorna DTO de saída para a API.
        await _repositorioTarefas.AdicionarAsync(tarefa, tokenCancelamento);

        return MapeadorDtoTarefa.ToDto(tarefa);
    }
}