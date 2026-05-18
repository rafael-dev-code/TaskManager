// Caso de uso responsável pela exportação de tarefas no formato PDF.
// Definir o tipo de conteúdo, extensão do arquivo e delegar a geração do PDF para o serviço apropriado.
using Application.DTOs;
using Application.Interfaces;
using Application.UseCases.Tasks;

namespace Application.UseCases.Export;

public sealed class ExportarTarefasPdfCasoDeUso : ExportarTarefasCasoDeUsoBase
{
    private readonly IServicoExportacaoTarefasPdf _servicoExportacaoPdf;

    public ExportarTarefasPdfCasoDeUso(ListarTarefasCasoDeUso casoDeUsoListagem, IServicoExportacaoTarefasPdf servicoExportacaoPdf)
        : base(casoDeUsoListagem)
    {
        _servicoExportacaoPdf = servicoExportacaoPdf;
    }

    public async Task<ResultadoArquivoExportacao> ExecuteAsync(ConsultaListarTarefas consulta, CancellationToken tokenCancelamento = default)
    {
        return await ExecutarExportacaoAsync(
            consulta,
            "application/pdf",
            "pdf",
            _servicoExportacaoPdf.Exportar,
            tokenCancelamento);
    }
}

