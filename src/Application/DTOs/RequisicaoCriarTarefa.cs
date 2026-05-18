// DTO de entrada utilizado para criação de tarefas.
// Usando IRequisicaoTarefa para padronização do contrato,
// aplicando valores padrão para status e prioridade.
namespace Application.DTOs;

public sealed class RequisicaoCriarTarefa : IRequisicaoTarefa
{
    public required string Titulo { get; init; }
    public string Descricao { get; init; } = string.Empty;
    public string Status { get; init; } = "pendente";
    public required string Categoria { get; init; }
    public string Prioridade { get; init; } = "media";
    public required DateTime DataVencimento { get; init; }
}

