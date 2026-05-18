// DTO utilizado para representar resultados paginados.
// Encapsula os itens retornados e dados de paginação,
// para manter o contrato da aplicação consistente e desacoplado
// da implementação de acesso a dados.
namespace Application.DTOs;

public sealed class ResultadoPaginado<T>
{
    public required IReadOnlyCollection<T> Itens { get; init; }
    public required int Pagina { get; init; }
    public required int TamanhoPagina { get; init; }
    public required int Total { get; init; }
}