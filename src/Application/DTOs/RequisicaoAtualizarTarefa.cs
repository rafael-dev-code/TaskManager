// DTO de entrada utilizado para atualização de tarefas.
// Usando IRequisicaoTarefa para reutilização e consistência,
// representando os dados enviados pelo cliente para alteração da tarefa.
namespace Application.DTOs;

public sealed class RequisicaoAtualizarTarefa : IRequisicaoTarefa
{
    public required string Titulo { get; init; }
    public string Descricao { get; init; } = string.Empty;
    public required string Status { get; init; }
    public required string Categoria { get; init; }
    public required string Prioridade { get; init; }
    public required DateTime DataVencimento { get; init; }
}
