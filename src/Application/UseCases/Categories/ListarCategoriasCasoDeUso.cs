// Caso de uso responsável por listar as categorias disponíveis.
// Recuperação dos dados por meio do repositório,
// também mantém a camada de aplicação desacoplada da infraestrutura.
using Domain.Interfaces;

namespace Application.UseCases.Categories;

public sealed class ListarCategoriasCasoDeUso
{
    private readonly IRepositorioCategorias _repositorioCategorias;

    public ListarCategoriasCasoDeUso(IRepositorioCategorias repositorioCategorias)
    {
        _repositorioCategorias = repositorioCategorias;
    }

    public Task<IReadOnlyCollection<string>> ExecuteAsync(CancellationToken tokenCancelamento = default)
    {
        // Caso de uso enxuto: apenas delega ao repositorio especializado.
        return _repositorioCategorias.ListarAsync(tokenCancelamento);
    }
}
