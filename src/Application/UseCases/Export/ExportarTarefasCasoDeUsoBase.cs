// Classe base para casos de uso de exportação.
// Centralizar a lógica comum de obtenção dos dados, validação e geração
// do arquivo, permitindo reutilização entre diferentes formatos.
using Application.Common;
using Application.DTOs;
using Application.UseCases.Tasks;

namespace Application.UseCases.Export;

public abstract class ExportarTarefasCasoDeUsoBase
{
    private readonly ListarTarefasCasoDeUso _casoDeUsoListagem;

    protected ExportarTarefasCasoDeUsoBase(ListarTarefasCasoDeUso casoDeUsoListagem)
    {
        _casoDeUsoListagem = casoDeUsoListagem;
    }

    protected async Task<ResultadoArquivoExportacao> ExecutarExportacaoAsync(
        ConsultaListarTarefas consulta,
        string tipoConteudo,
        string extensaoArquivo,
        Func<IReadOnlyCollection<TarefaDto>, byte[]> exportador,
        CancellationToken tokenCancelamento = default)
    {
        var resultadoListagem = await _casoDeUsoListagem.ExecuteAsync(consulta, tokenCancelamento);

        if (resultadoListagem.Itens.Count == 0)
        {
            throw new ArgumentException(ConstantesAplicacao.MensagemNenhumaTarefaParaExportar);
        }

        var bytes = exportador(resultadoListagem.Itens);

        return new ResultadoArquivoExportacao
        {
            Conteudo = bytes,
            TipoConteudo = tipoConteudo,
            NomeArquivo = $"tarefas-{DateTime.Today:yyyyMMdd}.{extensaoArquivo}"
        };
    }
}

