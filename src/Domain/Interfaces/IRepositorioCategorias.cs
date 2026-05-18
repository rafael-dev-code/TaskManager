// Responsável por operações de leitura de categorias no domínio.
namespace Domain.Interfaces;

public interface IRepositorioCategorias
{
    Task<IReadOnlyCollection<string>> ListarAsync(CancellationToken tokenCancelamento = default);
}