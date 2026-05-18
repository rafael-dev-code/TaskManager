// Caso de uso responsável pela exportação de tarefas no formato CSV.
// Definir o tipo de conteúdo, extensão do arquivo e delegar a geração do CSV para o serviço apropriado.
using Application.DTOs;
using Application.Interfaces;
using Application.UseCases.Tasks;

namespace Application.UseCases.Export;

public sealed class ExportarTarefasCsvCasoDeUso : ExportarTarefasCasoDeUsoBase
{
    private readonly IServicoExportacaoTarefasCsv _servicoExportacaoCsv;

    public ExportarTarefasCsvCasoDeUso(ListarTarefasCasoDeUso casoDeUsoListagem, IServicoExportacaoTarefasCsv servicoExportacaoCsv)
        : base(casoDeUsoListagem)
    {
        _servicoExportacaoCsv = servicoExportacaoCsv;
    }

    public async Task<ResultadoArquivoExportacao> ExecuteAsync(ConsultaListarTarefas consulta, CancellationToken tokenCancelamento = default)
    {
        return await ExecutarExportacaoAsync(
            consulta,
            "text/csv",
            "csv",
            _servicoExportacaoCsv.Exportar,
            tokenCancelamento);
    }
}

