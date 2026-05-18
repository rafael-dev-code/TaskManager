// Representar os parâmetros de consulta para listagem de tarefas.
// Encapsular filtros (status, categoria, busca) e dados de paginação.
namespace Application.DTOs;

public sealed class ConsultaListarTarefas
{
    public string? Status { get; init; }
    public string? Categoria { get; init; }
    public string? Busca { get; init; }
    public int Pagina { get; init; } = 1;
    public int TamanhoPagina { get; init; } = 10;
}
