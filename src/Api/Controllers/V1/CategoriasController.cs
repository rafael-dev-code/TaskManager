// Controller da API responsável pelos endpoints de categorias.
// Encaminha as requisições para o caso de uso de listagem.
// Mantém a separação entre API e lógica de negócio.
using Application.UseCases.Categories;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.V1;

[ApiController]
[Route("api/v1/categories")]
public sealed class CategoriasController : ControllerBase
{
    private readonly ListarCategoriasCasoDeUso _casoDeUsoListagemCategorias;

    public CategoriasController(ListarCategoriasCasoDeUso casoDeUsoListagemCategorias)
    {
        _casoDeUsoListagemCategorias = casoDeUsoListagemCategorias;
    }

    [HttpGet]
    public async Task<IActionResult> ListarAsync(CancellationToken tokenCancelamento = default)
    {
        var categorias = await _casoDeUsoListagemCategorias.ExecuteAsync(tokenCancelamento);
        return Ok(categorias);
    }
}

