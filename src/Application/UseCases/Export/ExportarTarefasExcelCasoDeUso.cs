// Caso de uso responsável pela exportação de tarefas no formato Excel.
// Definir o tipo de conteúdo, extensão do arquivo e delegar a geração do Excel para o serviço apropriado.
using Application.DTOs;
using Application.Interfaces;
using Application.UseCases.Tasks;

namespace Application.UseCases.Export;

public sealed class ExportarTarefasExcelCasoDeUso : ExportarTarefasCasoDeUsoBase
{
    private readonly IServicoExportacaoTarefasExcel _servicoExportacaoExcel;

    public ExportarTarefasExcelCasoDeUso(ListarTarefasCasoDeUso casoDeUsoListagem, IServicoExportacaoTarefasExcel servicoExportacaoExcel)
        : base(casoDeUsoListagem)
    {
        _servicoExportacaoExcel = servicoExportacaoExcel;
    }

    public async Task<ResultadoArquivoExportacao> ExecuteAsync(ConsultaListarTarefas consulta, CancellationToken tokenCancelamento = default)
    {
        return await ExecutarExportacaoAsync(
            consulta,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "xlsx",
            _servicoExportacaoExcel.Exportar,
            tokenCancelamento);
    }
}
