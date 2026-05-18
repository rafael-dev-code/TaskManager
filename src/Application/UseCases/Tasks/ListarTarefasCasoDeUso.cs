// Responsável por comandar o fluxo de listagem de tarefas,
// incluindo validação dos parâmetros de consulta, aplicação de filtros,
// controle de paginação e transformação das entidades de domínio em DTOs para resposta.
using Application.Common;
using Application.DTOs;
using Domain.Interfaces;
using FluentValidation;

namespace Application.UseCases.Tasks;

public sealed class ListarTarefasCasoDeUso
{
    private readonly IRepositorioTarefas _repositorioTarefas;
    private readonly IValidator<ConsultaListarTarefas> _validador;

    public ListarTarefasCasoDeUso(IRepositorioTarefas repositorioTarefas, IValidator<ConsultaListarTarefas> validador)
    {
        _repositorioTarefas = repositorioTarefas;
        _validador = validador;
    }

    public async Task<ResultadoPaginado<TarefaDto>> ExecuteAsync(ConsultaListarTarefas consulta, CancellationToken tokenCancelamento = default)
    {
        // Valida filtros e paginação recebidos.
        await _validador.ValidateAndThrowAsync(consulta, tokenCancelamento);

        // Parse opcional de status para filtro por enum de domínio.
        var possuiStatus = MapeadorEnumTarefa.TryParseStatus(consulta.Status, out var statusTarefa);

        // Consulta no repositório com filtros e paginação.
        var resultadoPaginado = await _repositorioTarefas.ListarAsync(
            possuiStatus ? statusTarefa : null,
            consulta.Categoria,
            consulta.Busca,
            consulta.Pagina,
            consulta.TamanhoPagina,
            tokenCancelamento);

        // Mapeia entidades para DTOs de retorno.
        return new ResultadoPaginado<TarefaDto>
        {
            Itens = resultadoPaginado.Itens.Select(MapeadorDtoTarefa.ToDto).ToArray(),
            Pagina = resultadoPaginado.Pagina,
            TamanhoPagina = resultadoPaginado.TamanhoPagina,
            Total = resultadoPaginado.Total
        };
    }
}