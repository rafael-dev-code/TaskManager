// Serviço de infra responsável por exportar tarefas para o formato CSV, 
// utilizando CsvHelper para serialização dos dados e geração de um arquivo em memória.
using System.Globalization;
using System.Text;
using Application.Common;
using Application.DTOs;
using Application.Interfaces;
using CsvHelper;

namespace Infra.Services;

public sealed class ServicoExportacaoTarefasCsv : IServicoExportacaoTarefasCsv
{

    public byte[] Exportar(IReadOnlyCollection<TarefaDto> tarefas)
    {
        using var fluxoMemoria = new MemoryStream();
        using var escritor = new StreamWriter(fluxoMemoria, Encoding.UTF8, leaveOpen: true);
        using var escritorCsv = new CsvWriter(escritor, CultureInfo.InvariantCulture);

        escritorCsv.Context.TypeConverterOptionsCache.GetOptions<DateTime>().Formats = [ConstantesAplicacao.FormatoDataPadrao];

        escritorCsv.WriteHeader<TarefaDto>();
        escritorCsv.NextRecord();

        foreach (var tarefa in tarefas)
        {
            escritorCsv.WriteRecord(tarefa);
            escritorCsv.NextRecord();
        }

        escritor.Flush();
        return fluxoMemoria.ToArray();
    }
}
