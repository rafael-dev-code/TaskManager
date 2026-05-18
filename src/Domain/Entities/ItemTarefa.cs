// Representa a entidade de domínio de uma tarefa, encapsulando seus dados
// e regras de negócio.
// Garantir que a entidade esteja sempre em um estado válido,
// aplicando regras no momento da criação e atualização.
using Domain.Enums;
using Domain.ValueObjects;
using DomainStatusTarefa = Domain.Enums.StatusTarefa;

namespace Domain.Entities;

public sealed class ItemTarefa
{
    public Guid Id { get; private set; }
    public string Titulo { get; private set; }
    public string Descricao { get; private set; }
    public DomainStatusTarefa Status { get; private set; }
    public string Categoria { get; private set; }
    public PrioridadeTarefa Prioridade { get; private set; }
    public DateTime DataVencimento { get; private set; }
    public DateTime CriadoEm { get; private set; }

    private ItemTarefa()
    {
        Titulo = string.Empty;
        Descricao = string.Empty;
        Categoria = string.Empty;
    }

    private ItemTarefa(
        Guid id,
        TituloTarefa titulo,
        string descricao,
        DomainStatusTarefa status,
        CategoriaTarefa categoria,
        PrioridadeTarefa prioridade,
        DateTime dataVencimento,
        DateTime criadoEm)
    {
        // Impede criação com datas vazias e garante consistência temporal.
        if (criadoEm == default)
        {
            throw new ArgumentException("A data de criação da tarefa é obrigatória.", nameof(criadoEm));
        }

        var criadoEmData = DateTime.SpecifyKind(criadoEm.Date, DateTimeKind.Unspecified);
        var dataVencimentoData = DateTime.SpecifyKind(dataVencimento.Date, DateTimeKind.Unspecified);

        ValidarDataVencimento(dataVencimentoData, criadoEmData, nameof(dataVencimento));

        Id = id;
        Titulo = titulo.Value;
        Descricao = (descricao ?? string.Empty).Trim();
        Status = status;
        Categoria = categoria.Value;
        Prioridade = prioridade;
        DataVencimento = dataVencimentoData;
        CriadoEm = criadoEmData;
    }

    public static ItemTarefa Criar(
        TituloTarefa titulo,
        string descricao,
        DomainStatusTarefa status,
        CategoriaTarefa categoria,
        PrioridadeTarefa prioridade,
        DateTime dataVencimento)
    {
        return new ItemTarefa(
            Guid.NewGuid(),
            titulo,
            descricao,
            status,
            categoria,
            prioridade,
            dataVencimento,
            DateTime.Today);
    }

    public void Atualizar(
        TituloTarefa titulo,
        string descricao,
        DomainStatusTarefa status,
        CategoriaTarefa categoria,
        PrioridadeTarefa prioridade,
        DateTime dataVencimento)
    {
        var dataVencimentoData = DateTime.SpecifyKind(dataVencimento.Date, DateTimeKind.Unspecified);
        ValidarDataVencimento(dataVencimentoData, CriadoEm, nameof(dataVencimento));

        Titulo = titulo.Value;
        Descricao = (descricao ?? string.Empty).Trim();
        Status = status;
        Categoria = categoria.Value;
        Prioridade = prioridade;
        DataVencimento = dataVencimentoData;
    }

    private static void ValidarDataVencimento(DateTime dataVencimentoData, DateTime criadoEmData, string nomeParametro)
    {
        if (dataVencimentoData == default)
        {
            throw new ArgumentException("A data de vencimento da tarefa é obrigatória.", nomeParametro);
        }

        if (dataVencimentoData < criadoEmData)
        {
            throw new ArgumentException("A data de vencimento não pode ser anterior à data de criação.", nomeParametro);
        }
    }

}