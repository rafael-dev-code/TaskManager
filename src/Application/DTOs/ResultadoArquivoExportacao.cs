// DTO utilizado para encapsular o resultado de exportações.
// Contém os dados do arquivo, seu tipo de conteúdo e o nome sugerido para download, 
// Permite que a API retorne arquivos de forma padronizada ao cliente.
namespace Application.DTOs;

public sealed class ResultadoArquivoExportacao
{
    public required byte[] Conteudo { get; init; }
    public required string TipoConteudo { get; init; }
    public required string NomeArquivo { get; init; }
}
