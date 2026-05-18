// Representa o resultado de uma consulta paginada no domínio, 
// contendo itens retornados e metadados de paginação.
namespace Domain.Interfaces;

public sealed class ResultadoConsultaPaginada<T>
{
    public required IReadOnlyCollection<T> Itens { get; init; }
    public required int Pagina { get; init; }
    public required int TamanhoPagina { get; init; }
    public required int Total { get; init; }
}
