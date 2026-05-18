// Definir contratos de resposta expostos pela API.
namespace Api.Contracts;

public sealed class RespostaErroApi
{
    public required DateTime Data { get; init; }
    public required string IdRastreio { get; init; }
    public required int Status { get; init; }
    public required string Codigo { get; init; }
    public required string Mensagem { get; init; }
    public IReadOnlyCollection<DetalheErroValidacaoApi>? Detalhes { get; init; }
}

public sealed class DetalheErroValidacaoApi
{
    public required string Campo { get; init; }
    public required string Erro { get; init; }
}
