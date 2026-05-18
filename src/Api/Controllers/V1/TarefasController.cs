// Define endpoints HTTP da API para gerenciamento de tarefas.
// Implementa operações de CRUD e exportação, utilizando os casos de uso correspondentes.
// Mantém a separação entre API e lógica de negócio.
using Application.DTOs;
using Application.UseCases.Export;
using Application.UseCases.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.V1;

[ApiController]
[Route("api/v1/tasks")]
public sealed class TarefasController : ControllerBase
{
    private readonly ListarTarefasCasoDeUso _casoDeUsoListagem;
    private readonly ObterTarefaPorIdCasoDeUso _casoDeUsoBuscaPorId;
    private readonly CriarTarefaCasoDeUso _casoDeUsoCriacao;
    private readonly AtualizarTarefaCasoDeUso _casoDeUsoAtualizacao;
    private readonly ExcluirTarefaCasoDeUso _casoDeUsoExclusao;
    private readonly ExportarTarefasCsvCasoDeUso _casoDeUsoExportacaoCsv;
    private readonly ExportarTarefasPdfCasoDeUso _casoDeUsoExportacaoPdf;
    private readonly ExportarTarefasExcelCasoDeUso _casoDeUsoExportacaoExcel;

    public TarefasController(
        ListarTarefasCasoDeUso casoDeUsoListagem,
        ObterTarefaPorIdCasoDeUso casoDeUsoBuscaPorId,
        CriarTarefaCasoDeUso casoDeUsoCriacao,
        AtualizarTarefaCasoDeUso casoDeUsoAtualizacao,
        ExcluirTarefaCasoDeUso casoDeUsoExclusao,
        ExportarTarefasCsvCasoDeUso casoDeUsoExportacaoCsv,
        ExportarTarefasPdfCasoDeUso casoDeUsoExportacaoPdf,
        ExportarTarefasExcelCasoDeUso casoDeUsoExportacaoExcel)
    {
        _casoDeUsoListagem = casoDeUsoListagem;
        _casoDeUsoBuscaPorId = casoDeUsoBuscaPorId;
        _casoDeUsoCriacao = casoDeUsoCriacao;
        _casoDeUsoAtualizacao = casoDeUsoAtualizacao;
        _casoDeUsoExclusao = casoDeUsoExclusao;
        _casoDeUsoExportacaoCsv = casoDeUsoExportacaoCsv;
        _casoDeUsoExportacaoPdf = casoDeUsoExportacaoPdf;
        _casoDeUsoExportacaoExcel = casoDeUsoExportacaoExcel;
    }

    [HttpGet]
    public async Task<IActionResult> ListarAsync(
        // Name preserva as chaves de query string do contrato publico.
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "category")] string? categoria,
        [FromQuery(Name = "search")] string? busca,
        [FromQuery(Name = "page")] int pagina = 1,
        CancellationToken tokenCancelamento = default)
    {
        var resultado = await _casoDeUsoListagem.ExecuteAsync(new ConsultaListarTarefas
        {
            Status = status,
            Categoria = categoria,
            Busca = busca,
            Pagina = pagina,
            TamanhoPagina = 10
        }, tokenCancelamento);

        return Ok(resultado);
    }

    [HttpGet("{id:guid}", Name = "GetTaskById")]
    public async Task<IActionResult> ObterPorIdAsync([FromRoute(Name = "id")] Guid identificador, CancellationToken tokenCancelamento = default)
    {
        var resultado = await _casoDeUsoBuscaPorId.ExecuteAsync(identificador, tokenCancelamento);
        if (resultado is null)
        {
            return NotFound();
        }

        return Ok(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> CriarAsync([FromBody] RequisicaoCriarTarefa requisicao, CancellationToken tokenCancelamento = default)
    {
        var tarefaCriada = await _casoDeUsoCriacao.ExecuteAsync(requisicao, tokenCancelamento);
        return CreatedAtRoute("GetTaskById", new { id = tarefaCriada.Id }, tarefaCriada);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> AtualizarAsync([FromRoute(Name = "id")] Guid identificador, [FromBody] RequisicaoAtualizarTarefa requisicao, CancellationToken tokenCancelamento = default)
    {
        var tarefaAtualizada = await _casoDeUsoAtualizacao.ExecuteAsync(identificador, requisicao, tokenCancelamento);
        if (tarefaAtualizada is null)
        {
            return NotFound();
        }

        return Ok(tarefaAtualizada);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> ExcluirAsync([FromRoute(Name = "id")] Guid identificador, CancellationToken tokenCancelamento = default)
    {
        var tarefaExcluida = await _casoDeUsoExclusao.ExecuteAsync(identificador, tokenCancelamento);
        if (!tarefaExcluida)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet("export/csv")]
    public async Task<IActionResult> ExportarCsvAsync(
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "category")] string? categoria,
        [FromQuery(Name = "search")] string? busca,
        CancellationToken tokenCancelamento = default)
    {
        // Exportacao usa janela maior para reduzir chamadas no frontend.
        var arquivoExportacao = await _casoDeUsoExportacaoCsv.ExecuteAsync(new ConsultaListarTarefas
        {
            Status = status,
            Categoria = categoria,
            Busca = busca,
            Pagina = 1,
            TamanhoPagina = 1000
        }, tokenCancelamento);

        return File(arquivoExportacao.Conteudo, arquivoExportacao.TipoConteudo, arquivoExportacao.NomeArquivo);
    }

    [HttpGet("export/pdf")]
    public async Task<IActionResult> ExportarPdfAsync(
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "category")] string? categoria,
        [FromQuery(Name = "search")] string? busca,
        CancellationToken tokenCancelamento = default)
    {
        var arquivoExportacao = await _casoDeUsoExportacaoPdf.ExecuteAsync(new ConsultaListarTarefas
        {
            Status = status,
            Categoria = categoria,
            Busca = busca,
            Pagina = 1,
            TamanhoPagina = 1000
        }, tokenCancelamento);

        return File(arquivoExportacao.Conteudo, arquivoExportacao.TipoConteudo, arquivoExportacao.NomeArquivo);
    }

    [HttpGet("export/xlsx")]
    public async Task<IActionResult> ExportarExcelAsync(
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "category")] string? categoria,
        [FromQuery(Name = "search")] string? busca,
        CancellationToken tokenCancelamento = default)
    {
        var arquivoExportacao = await _casoDeUsoExportacaoExcel.ExecuteAsync(new ConsultaListarTarefas
        {
            Status = status,
            Categoria = categoria,
            Busca = busca,
            Pagina = 1,
            TamanhoPagina = 1000
        }, tokenCancelamento);

        return File(arquivoExportacao.Conteudo, arquivoExportacao.TipoConteudo, arquivoExportacao.NomeArquivo);
    }
}

