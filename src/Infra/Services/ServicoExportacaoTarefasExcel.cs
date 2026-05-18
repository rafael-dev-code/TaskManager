// Serviço de infra responsável por exportar tarefas para o formato Excel(.xlsx), 
// utilizando ClosedXML para criação da planilha, estruturação de colunas, 
// formatação de dados e geração do arquivo em memória.
using Application.Common;
using Application.DTOs;
using Application.Interfaces;
using ClosedXML.Excel;

namespace Infra.Services;

public sealed class ServicoExportacaoTarefasExcel : IServicoExportacaoTarefasExcel
{

    public byte[] Exportar(IReadOnlyCollection<TarefaDto> tarefas)
    {
        using var workbook = new XLWorkbook();
        var planilha = workbook.Worksheets.Add("Tarefas");

        planilha.Cell(1, 1).Value = "Id";
        planilha.Cell(1, 2).Value = "Titulo";
        planilha.Cell(1, 3).Value = "Descricao";
        planilha.Cell(1, 4).Value = "Status";
        planilha.Cell(1, 5).Value = "Categoria";
        planilha.Cell(1, 6).Value = "Prioridade";
        planilha.Cell(1, 7).Value = "DataVencimento";
        planilha.Cell(1, 8).Value = "CriadoEm";

        var cabecalho = planilha.Range(1, 1, 1, 8);
        cabecalho.Style.Font.Bold = true;

        var linha = 2;
        foreach (var tarefa in tarefas)
        {
            planilha.Cell(linha, 1).Value = tarefa.Id.ToString();
            planilha.Cell(linha, 2).Value = tarefa.Titulo;
            planilha.Cell(linha, 3).Value = tarefa.Descricao;
            planilha.Cell(linha, 4).Value = tarefa.Status;
            planilha.Cell(linha, 5).Value = tarefa.Categoria;
            planilha.Cell(linha, 6).Value = tarefa.Prioridade;
            planilha.Cell(linha, 7).Value = tarefa.DataVencimento;
            planilha.Cell(linha, 8).Value = tarefa.CriadoEm;
            linha++;
        }

        planilha.Column(7).Style.DateFormat.Format = ConstantesAplicacao.FormatoDataPadrao;
        planilha.Column(8).Style.DateFormat.Format = ConstantesAplicacao.FormatoDataPadrao;
        planilha.Range(1, 1, Math.Max(linha - 1, 1), 8).SetAutoFilter();
        planilha.Columns(1, 8).AdjustToContents();

        using var fluxoMemoria = new MemoryStream();
        workbook.SaveAs(fluxoMemoria);
        return fluxoMemoria.ToArray();
    }
}
