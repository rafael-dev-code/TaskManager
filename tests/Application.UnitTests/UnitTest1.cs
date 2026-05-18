// Testes unitários da camada de domínio e aplicação, validando regras de negócio, Value Objects e 
// comportamento da entidade ItemTarefa.
using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;

namespace Application.UnitTests;

public class UnitTest1
{
    [Fact] // Valida se o construtor de TituloTarefa remove espaços em branco nas extremidades do título.
    public void TituloTarefa_DeveRemoverEspacosNasPontas()
    {
        var titulo = new TituloTarefa("  Planejar sprint  ");

        Assert.Equal("Planejar sprint", titulo.Value);
    }

    [Fact] // Valida se o construtor de TituloTarefa lança exceção quando o valor é vazio.
    public void TituloTarefa_DeveLancarExcecao_QuandoVazio()
    {
        var excecao = Assert.Throws<ArgumentException>(() => new TituloTarefa("   "));

        Assert.Equal("value", excecao.ParamName);
    }

    [Fact] // Valida se o construtor de CategoriaTarefa lança exceção quando o valor excede o tamanho máximo.
    public void CategoriaTarefa_DeveLancarExcecao_QuandoExcedeTamanhoMaximo()
    {
        var valorInvalido = new string('A', CategoriaTarefa.MaxLength + 1);

        var excecao = Assert.Throws<ArgumentException>(() => new CategoriaTarefa(valorInvalido));

        Assert.Equal("value", excecao.ParamName);
    }

    [Fact] // Valida se o método Criar de ItemTarefa mantém apenas a data na data de vencimento e preenche os campos corretamente.
    public void ItemTarefa_Criar_DeveManterSomenteDataEPreencherCampos()
    {
        var dataVencimentoLocal = new DateTime(2026, 4, 30, 18, 0, 0, DateTimeKind.Local);

        var tarefa = ItemTarefa.Criar(
            new TituloTarefa("Titulo"),
            "  descricao com espacos  ",
            StatusTarefa.Pending,
            new CategoriaTarefa("Categoria"),
            PrioridadeTarefa.High,
            dataVencimentoLocal);

        Assert.Equal("Titulo", tarefa.Titulo);
        Assert.Equal("descricao com espacos", tarefa.Descricao);
        Assert.Equal(StatusTarefa.Pending, tarefa.Status);
        Assert.Equal("Categoria", tarefa.Categoria);
        Assert.Equal(PrioridadeTarefa.High, tarefa.Prioridade);
        Assert.Equal(new DateTime(2026, 4, 30), tarefa.DataVencimento);
        Assert.Equal(DateTimeKind.Unspecified, tarefa.DataVencimento.Kind);
        Assert.Equal(new DateTime(tarefa.CriadoEm.Year, tarefa.CriadoEm.Month, tarefa.CriadoEm.Day), tarefa.CriadoEm);
        Assert.Equal(DateTimeKind.Unspecified, tarefa.CriadoEm.Kind);
        Assert.Equal(0, tarefa.CriadoEm.Hour);
        Assert.Equal(0, tarefa.CriadoEm.Minute);
        Assert.Equal(0, tarefa.CriadoEm.Second);
    }

    [Fact] // Valida se o método Atualizar de ItemTarefa lança exceção quando a data de vencimento é padrão.
    public void ItemTarefa_Atualizar_DeveLancarExcecao_QuandoDataVencimentoPadrao()
    {
        var tarefa = ItemTarefa.Criar(
            new TituloTarefa("Titulo"),
            "Descricao",
            StatusTarefa.Pending,
            new CategoriaTarefa("Categoria"),
            PrioridadeTarefa.Medium,
            DateTime.Today.AddDays(1));

        var excecao = Assert.Throws<ArgumentException>(() =>
            tarefa.Atualizar(
                new TituloTarefa("Novo titulo"),
                "Nova descricao",
                StatusTarefa.Done,
                new CategoriaTarefa("Nova categoria"),
                PrioridadeTarefa.Low,
                default));

        Assert.Equal("dataVencimento", excecao.ParamName);
    }

    [Fact] // Valida se o método Atualizar de ItemTarefa lança exceção quando a data de vencimento é anterior à data de criação.
    public void ItemTarefa_Atualizar_DeveLancarExcecao_QuandoDataVencimentoAnteriorAoCriadoEm()
    {
        var tarefa = ItemTarefa.Criar(
            new TituloTarefa("Titulo"),
            "Descricao",
            StatusTarefa.Pending,
            new CategoriaTarefa("Categoria"),
            PrioridadeTarefa.Medium,
            DateTime.Today.AddDays(2));

        var excecao = Assert.Throws<ArgumentException>(() =>
            tarefa.Atualizar(
                new TituloTarefa("Titulo atualizado"),
                "Descricao atualizada",
                StatusTarefa.InProgress,
                new CategoriaTarefa("Categoria"),
                PrioridadeTarefa.Medium,
                tarefa.CriadoEm.AddDays(-1)));

        Assert.Equal("dataVencimento", excecao.ParamName);
    }

    [Fact] // Valida se o método Atualizar de ItemTarefa permite a transição de status de Concluída para Em Andamento.
    public void ItemTarefa_Atualizar_DevePermitirTransicaoDeConcluidaParaEmAndamento()
    {
        var tarefa = ItemTarefa.Criar(
            new TituloTarefa("Titulo"),
            "Descricao",
            StatusTarefa.Pending,
            new CategoriaTarefa("Categoria"),
            PrioridadeTarefa.Medium,
            DateTime.Today.AddDays(3));

        tarefa.Atualizar(
            new TituloTarefa("Titulo concluido"),
            "Descricao",
            StatusTarefa.Done,
            new CategoriaTarefa("Categoria"),
            PrioridadeTarefa.Medium,
            DateTime.Today.AddDays(3));

        tarefa.Atualizar(
            new TituloTarefa("Titulo reaberto"),
            "Descricao",
            StatusTarefa.InProgress,
            new CategoriaTarefa("Categoria"),
            PrioridadeTarefa.Medium,
            DateTime.Today.AddDays(3));

        Assert.Equal(StatusTarefa.InProgress, tarefa.Status);
    }

}