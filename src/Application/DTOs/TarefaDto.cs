// DTO de saída para representar uma tarefa no contrato da API.
// Encapsula os dados necessários para o cliente, desacoplando o modelo de domínio
// e permitindo controle sobre formatação e valores expostos (como enums e datas).
namespace Application.DTOs;

public sealed class TarefaDto
{
    public required Guid Id { get; init; }
    public required string Titulo { get; init; }
    public required string Descricao { get; init; }
    public required string Status { get; init; }
    public required string Categoria { get; init; }
    public required string Prioridade { get; init; }
    public required DateTime DataVencimento { get; init; }
    public required DateTime CriadoEm { get; init; }
}
