// Serviço de infraestrutura responsável por exportar tarefas para o formato PDF, 
// utilizando QuestPDF para geração do documento, formatação de layout em 
// tabela e composição do relatório com cabeçalho, conteúdo e rodapé paginado.
using Application.Common;
using Application.DTOs;
using Application.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Infra.Services;

public sealed class ServicoExportacaoTarefasPdf : IServicoExportacaoTarefasPdf
{

    public byte[] Exportar(IReadOnlyCollection<TarefaDto> tarefas)
    {
        var documento = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(coluna =>
                {
                    coluna.Item().Text("Relatorio de Tarefas").Bold().FontSize(16);
                    coluna.Item().Text($"Gerado em: {DateTime.Today.ToString(ConstantesAplicacao.FormatoDataPadrao)}").FontSize(9).FontColor(Colors.Grey.Darken2);
                });

                page.Content().PaddingVertical(10).Table(tabela =>
                {
                    tabela.ColumnsDefinition(colunas =>
                    {
                        colunas.RelativeColumn(3); // Id
                        colunas.RelativeColumn(3); // Titulo
                        colunas.RelativeColumn(4); // Descricao
                        colunas.RelativeColumn(2); // Status
                        colunas.RelativeColumn(2); // Categoria
                        colunas.RelativeColumn(2); // Prioridade
                        colunas.RelativeColumn(2); // DataVencimento
                        colunas.RelativeColumn(2); // CriadoEm
                    });

                    tabela.Header(cabecalho =>
                    {
                        cabecalho.Cell().Element(EstiloCabecalho).Text("Id");
                        cabecalho.Cell().Element(EstiloCabecalho).Text("Título");
                        cabecalho.Cell().Element(EstiloCabecalho).Text("Descrição");
                        cabecalho.Cell().Element(EstiloCabecalho).Text("Status");
                        cabecalho.Cell().Element(EstiloCabecalho).Text("Categoria");
                        cabecalho.Cell().Element(EstiloCabecalho).Text("Prioridade");
                        cabecalho.Cell().Element(EstiloCabecalho).Text("Data de Vencimento");
                        cabecalho.Cell().Element(EstiloCabecalho).Text("Criado Em");
                    });

                    foreach (var tarefa in tarefas)
                    {
                        tabela.Cell().Element(EstiloCelula).Text(tarefa.Id.ToString());
                        tabela.Cell().Element(EstiloCelula).Text(tarefa.Titulo);
                        tabela.Cell().Element(EstiloCelula).Text(tarefa.Descricao);
                        tabela.Cell().Element(EstiloCelula).Text(tarefa.Status);
                        tabela.Cell().Element(EstiloCelula).Text(tarefa.Categoria);
                        tabela.Cell().Element(EstiloCelula).Text(tarefa.Prioridade);
                        tabela.Cell().Element(EstiloCelula).Text(tarefa.DataVencimento.ToUniversalTime().ToString(ConstantesAplicacao.FormatoDataPadrao));
                        tabela.Cell().Element(EstiloCelula).Text(tarefa.CriadoEm.ToUniversalTime().ToString(ConstantesAplicacao.FormatoDataPadrao));
                    }
                });

                page.Footer()
                    .AlignCenter()
                    .Text(texto =>
                    {
                        texto.Span("Pagina ");
                        texto.CurrentPageNumber();
                        texto.Span(" de ");
                        texto.TotalPages();
                    });
            });
        });

        return documento.GeneratePdf();
    }

    private static IContainer EstiloCabecalho(IContainer container)
    {
        return container
            .Background(Colors.Grey.Lighten2)
            .Padding(5)
            .DefaultTextStyle(x => x.Bold());
    }

    private static IContainer EstiloCelula(IContainer container)
    {
        return container
            .BorderBottom(1)
            .BorderColor(Colors.Grey.Lighten2)
            .PaddingVertical(4)
            .PaddingHorizontal(5);
    }
}