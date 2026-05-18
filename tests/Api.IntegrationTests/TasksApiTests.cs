// Testes de integração da API responsáveis por validar o fluxo completo de tarefas, 
// incluindo criação, consulta, filtros, ordenação, validações, operações de atualização e exclusão, 
// além da verificação das exportações em CSV, PDF e Excel e padronização de respostas de erro.
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Api.IntegrationTests;

public sealed class TasksApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public TasksApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact] // Valida o fluxo completo de criação de uma tarefa e sua recuperação por ID.
    public async Task Post_Then_GetById_ShouldReturnCreatedTask()
    {
        var titulo = $"Prepare quarterly planning-{Guid.NewGuid():N}";

        var createPayload = new
        {
            titulo,
            descricao = "Collect metrics and build roadmap",
            status = "pendente",
            categoria = "Planning",
            prioridade = "alta",
            dataVencimento = DateTime.Today.AddDays(7)
        };

        var createResponse = await _client.PostAsJsonAsync("/api/v1/tasks", createPayload);
        createResponse.EnsureSuccessStatusCode();

        var createdBody = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var taskId = createdBody.GetProperty("id").GetGuid();

        var getResponse = await _client.GetAsync($"/api/v1/tasks/{taskId}");
        getResponse.EnsureSuccessStatusCode();

        var getBody = await getResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(taskId, getBody.GetProperty("id").GetGuid());
        Assert.Equal(titulo, getBody.GetProperty("titulo").GetString());
        Assert.Equal("pendente", getBody.GetProperty("status").GetString());
        Assert.Equal("alta", getBody.GetProperty("prioridade").GetString());
        Assert.Matches(new Regex("^\\d{2}/\\d{2}/\\d{4}$"), getBody.GetProperty("dataVencimento").GetString() ?? string.Empty);
        Assert.Matches(new Regex("^\\d{2}/\\d{2}/\\d{4}$"), getBody.GetProperty("criadoEm").GetString() ?? string.Empty);
    }

    [Fact] // Valida se a API aceita datas no formato (dd/MM/yyyy) para o campo dataVencimento.
    public async Task Post_ComFormato_DeveAceitarDataVencimento()
    {
                var titulo = $"Tarefa-{Guid.NewGuid():N}";
        var resposta = await _client.PostAsJsonAsync("/api/v1/tasks", new
        {
            titulo,
            descricao = "Nova Tarefa",
            status = "concluida",
            categoria = "Teste",
            prioridade = "baixa",
            dataVencimento = "22/04/2026"
        });

        resposta.EnsureSuccessStatusCode();

        var corpoResposta = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Matches(new Regex("^22/04/2026$"), corpoResposta.GetProperty("dataVencimento").GetString() ?? string.Empty);
    }

    [Fact] // Valida se a API retorna apenas tarefas que correspondem aos filtros fornecidos.
    public async Task Get_WithFilters_ShouldReturnMatchingTasksOnly()
    {
        var tituloBackend = $"Backend API refactor-{Guid.NewGuid():N}";
        var tituloOffice = $"Office maintenance-{Guid.NewGuid():N}";

        await _client.PostAsJsonAsync("/api/v1/tasks", new
        {
            titulo = tituloBackend,
            descricao = "Clean Architecture hardening",
            status = "em-andamento",
            categoria = "Engineering",
            prioridade = "media",
            dataVencimento = DateTime.Today.AddDays(4)
        });

        await _client.PostAsJsonAsync("/api/v1/tasks", new
        {
            titulo = tituloOffice,
            descricao = "General operations",
            status = "concluida",
            categoria = "Operations",
            prioridade = "baixa",
            dataVencimento = DateTime.Today.AddDays(2)
        });

        var listResponse = await _client.GetAsync("/api/v1/tasks?status=em-andamento&category=Engineering&search=Backend&page=1");
        listResponse.EnsureSuccessStatusCode();

        var listBody = await listResponse.Content.ReadFromJsonAsync<JsonElement>();
        var items = listBody.GetProperty("itens").EnumerateArray().ToList();

        Assert.NotEmpty(items);
        Assert.All(items, item =>
        {
            Assert.Equal("em-andamento", item.GetProperty("status").GetString());
            Assert.Equal("Engineering", item.GetProperty("categoria").GetString());
            Assert.Contains("Backend", item.GetProperty("titulo").GetString());
        });
    }

    [Fact] // Valida o fluxo completo de atualização, exclusão e exportação de tarefas em CSV, PDF e Excel.
    public async Task Put_Delete_And_ExportCsvPdfXlsx_ShouldBehaveAsExpected()
    {
        var tituloOriginal = $"Prepare export dataset-{Guid.NewGuid():N}";
        var tituloAtualizado = $"Prepare export dataset - updated-{Guid.NewGuid():N}";

        var createResponse = await _client.PostAsJsonAsync("/api/v1/tasks", new
        {
            titulo = tituloOriginal,
            descricao = "CSV verification",
            status = "pendente",
            categoria = "Reporting",
            prioridade = "media",
            dataVencimento = DateTime.Today.AddDays(3)
        });
        createResponse.EnsureSuccessStatusCode();

        var createdBody = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var taskId = createdBody.GetProperty("id").GetGuid();

        var updateResponse = await _client.PutAsJsonAsync($"/api/v1/tasks/{taskId}", new
        {
            titulo = tituloAtualizado,
            descricao = "CSV verification updated",
            status = "concluida",
            categoria = "Reporting",
            prioridade = "alta",
            dataVencimento = DateTime.Today.AddDays(5)
        });
        updateResponse.EnsureSuccessStatusCode();

        var categoriesResponse = await _client.GetAsync("/api/v1/categories");
        categoriesResponse.EnsureSuccessStatusCode();
        var categories = await categoriesResponse.Content.ReadFromJsonAsync<List<string>>();
        Assert.Contains("Reporting", categories ?? new List<string>());

        var exportResponse = await _client.GetAsync("/api/v1/tasks/export/csv?category=Reporting");
        exportResponse.EnsureSuccessStatusCode();
        Assert.Equal("text/csv", exportResponse.Content.Headers.ContentType?.MediaType);

        var csv = await exportResponse.Content.ReadAsStringAsync();
        Assert.Contains(tituloAtualizado, csv);

        var exportPdfResponse = await _client.GetAsync("/api/v1/tasks/export/pdf?category=Reporting");
        exportPdfResponse.EnsureSuccessStatusCode();
        Assert.Equal("application/pdf", exportPdfResponse.Content.Headers.ContentType?.MediaType);

        var pdf = await exportPdfResponse.Content.ReadAsByteArrayAsync();
        Assert.True(pdf.Length > 4);
        Assert.Equal('%', (char)pdf[0]);
        Assert.Equal('P', (char)pdf[1]);
        Assert.Equal('D', (char)pdf[2]);
        Assert.Equal('F', (char)pdf[3]);

        var exportXlsxResponse = await _client.GetAsync("/api/v1/tasks/export/xlsx?category=Reporting");
        exportXlsxResponse.EnsureSuccessStatusCode();
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", exportXlsxResponse.Content.Headers.ContentType?.MediaType);

        var xlsx = await exportXlsxResponse.Content.ReadAsByteArrayAsync();
        Assert.True(xlsx.Length > 4);
        Assert.Equal('P', (char)xlsx[0]);
        Assert.Equal('K', (char)xlsx[1]);

        var deleteResponse = await _client.DeleteAsync($"/api/v1/tasks/{taskId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getDeletedResponse = await _client.GetAsync($"/api/v1/tasks/{taskId}");
        Assert.Equal(HttpStatusCode.NotFound, getDeletedResponse.StatusCode);
    }

    [Fact] // Valida se a API retorna erros padronizados com detalhes de validação para requisições inválidas.
    public async Task InvalidQuery_ShouldReturnStandardizedErrorPayload()
    {
        var response = await _client.GetAsync("/api/v1/tasks?page=0");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(400, body.GetProperty("status").GetInt32());
        Assert.Equal("validation_error", body.GetProperty("codigo").GetString());
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("mensagem").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("idRastreio").GetString()));

        var details = body.GetProperty("detalhes").EnumerateArray().ToList();
        Assert.NotEmpty(details);
    }

    [Fact] // Valida se a API retorna BadRequest quando o título da tarefa já existe.
    public async Task Post_DeveRetornarBadRequest_QuandoTituloJaExiste()
    {
        var tituloDuplicado = $"Duplicada-{Guid.NewGuid():N}";

        var primeiraResposta = await _client.PostAsJsonAsync("/api/v1/tasks", new
        {
            titulo = tituloDuplicado,
            descricao = "Primeira tarefa",
            status = "pendente",
            categoria = "Teste",
            prioridade = "media",
            dataVencimento = DateTime.Today.AddDays(5)
        });
        primeiraResposta.EnsureSuccessStatusCode();

        var segundaResposta = await _client.PostAsJsonAsync("/api/v1/tasks", new
        {
            titulo = tituloDuplicado,
            descricao = "Segunda tarefa",
            status = "concluida",
            categoria = "Teste",
            prioridade = "alta",
            dataVencimento = DateTime.Today.AddDays(7)
        });

        Assert.Equal(HttpStatusCode.BadRequest, segundaResposta.StatusCode);
    }

    [Fact] // Valida se a API retorna erros de validação padronizados quando a descrição da tarefa é vazia.
    public async Task Post_DeveRetornarValidationError_QuandoDescricaoForVazia()
    {
        var resposta = await _client.PostAsJsonAsync("/api/v1/tasks", new
        {
            titulo = $"SemDescricao-{Guid.NewGuid():N}",
            descricao = "",
            status = "pendente",
            categoria = "Teste",
            prioridade = "media",
            dataVencimento = DateTime.Today.AddDays(5)
        });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);

        var corpo = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("validation_error", corpo.GetProperty("codigo").GetString());
        Assert.Equal("A descrição da tarefa é obrigatória.", corpo.GetProperty("mensagem").GetString());

        var detalhes = corpo.GetProperty("detalhes").EnumerateArray().ToList();
        Assert.Contains(detalhes, d =>
            string.Equals(d.GetProperty("campo").GetString(), "Descricao", StringComparison.OrdinalIgnoreCase));
    }

    [Fact] // Valida se a API retorna BadRequest quando o título atualizado já existe em outra tarefa.
    public async Task Put_DeveRetornarBadRequest_QuandoNovoTituloJaExisteEmOutraTarefa()
    {
        var tituloBase = $"Base-{Guid.NewGuid():N}";
        var tituloAlvo = $"Alvo-{Guid.NewGuid():N}";

        var tarefaBaseResponse = await _client.PostAsJsonAsync("/api/v1/tasks", new
        {
            titulo = tituloBase,
            descricao = "Tarefa base",
            status = "pendente",
            categoria = "Teste",
            prioridade = "baixa",
            dataVencimento = DateTime.Today.AddDays(3)
        });
        tarefaBaseResponse.EnsureSuccessStatusCode();

        var tarefaAlvoResponse = await _client.PostAsJsonAsync("/api/v1/tasks", new
        {
            titulo = tituloAlvo,
            descricao = "Tarefa alvo",
            status = "em-andamento",
            categoria = "Teste",
            prioridade = "media",
            dataVencimento = DateTime.Today.AddDays(4)
        });
        tarefaAlvoResponse.EnsureSuccessStatusCode();

        var tarefaAlvoBody = await tarefaAlvoResponse.Content.ReadFromJsonAsync<JsonElement>();
        var tarefaAlvoId = tarefaAlvoBody.GetProperty("id").GetGuid();

        var tentativaResposta = await _client.PutAsJsonAsync($"/api/v1/tasks/{tarefaAlvoId}", new
        {
            titulo = tituloBase,
            descricao = "Tentativa de duplicar",
            status = "em-andamento",
            categoria = "Teste",
            prioridade = "alta",
            dataVencimento = DateTime.Today.AddDays(6)
        });

        Assert.Equal(HttpStatusCode.BadRequest, tentativaResposta.StatusCode);
    }

    [Fact] // Valida se a API retorna erro padronizado quando não houver tarefas para exportação.
    public async Task Exportacoes_DevemRetornarErroPadronizado_QuandoNaoHouverTarefas()
    {
        var categoriaSemDados = $"SemDados-{Guid.NewGuid():N}";

        var csvResponse = await _client.GetAsync($"/api/v1/tasks/export/csv?category={categoriaSemDados}");
        var pdfResponse = await _client.GetAsync($"/api/v1/tasks/export/pdf?category={categoriaSemDados}");
        var xlsxResponse = await _client.GetAsync($"/api/v1/tasks/export/xlsx?category={categoriaSemDados}");

        Assert.Equal(HttpStatusCode.BadRequest, csvResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, pdfResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, xlsxResponse.StatusCode);

        var csvBody = await csvResponse.Content.ReadFromJsonAsync<JsonElement>();
        var pdfBody = await pdfResponse.Content.ReadFromJsonAsync<JsonElement>();
        var xlsxBody = await xlsxResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal("invalid_argument", csvBody.GetProperty("codigo").GetString());
        Assert.Equal("invalid_argument", pdfBody.GetProperty("codigo").GetString());
        Assert.Equal("invalid_argument", xlsxBody.GetProperty("codigo").GetString());
    }

    [Fact]  // Valida se a API retorna tarefas ordenadas por prioridade (alta, média, baixa) 
            // e depois por data de vencimento (mais próxima primeiro).
    public async Task Get_DeveOrdenarPorPrioridadeEDepoisPorVencimento()
    {
        var categoriaOrdenacao = $"Ordenacao-{Guid.NewGuid():N}";
        var tituloAltaMaisProxima = $"Alta-Proxima-{Guid.NewGuid():N}";
        var tituloAltaMaisDistante = $"Alta-Distante-{Guid.NewGuid():N}";
        var tituloMedia = $"Media-{Guid.NewGuid():N}";
        var tituloBaixa = $"Baixa-{Guid.NewGuid():N}";

        (await _client.PostAsJsonAsync("/api/v1/tasks", new
        {
            titulo = tituloAltaMaisDistante,
            descricao = "Prioridade alta com vencimento mais distante",
            status = "pendente",
            categoria = categoriaOrdenacao,
            prioridade = "alta",
            dataVencimento = DateTime.Today.AddDays(10)
        })).EnsureSuccessStatusCode();

        (await _client.PostAsJsonAsync("/api/v1/tasks", new
        {
            titulo = tituloAltaMaisProxima,
            descricao = "Prioridade alta com vencimento mais proximo",
            status = "pendente",
            categoria = categoriaOrdenacao,
            prioridade = "alta",
            dataVencimento = DateTime.Today.AddDays(3)
        })).EnsureSuccessStatusCode();

        (await _client.PostAsJsonAsync("/api/v1/tasks", new
        {
            titulo = tituloMedia,
            descricao = "Prioridade media",
            status = "pendente",
            categoria = categoriaOrdenacao,
            prioridade = "media",
            dataVencimento = DateTime.Today.AddDays(1)
        })).EnsureSuccessStatusCode();

        (await _client.PostAsJsonAsync("/api/v1/tasks", new
        {
            titulo = tituloBaixa,
            descricao = "Prioridade baixa",
            status = "pendente",
            categoria = categoriaOrdenacao,
            prioridade = "baixa",
            dataVencimento = DateTime.Today.AddDays(1)
        })).EnsureSuccessStatusCode();

        var resposta = await _client.GetAsync($"/api/v1/tasks?category={categoriaOrdenacao}&page=1");
        resposta.EnsureSuccessStatusCode();

        var corpo = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        var titulos = corpo.GetProperty("itens").EnumerateArray()
            .Select(x => x.GetProperty("titulo").GetString())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        Assert.Equal(new[]
        {
            tituloAltaMaisProxima,
            tituloAltaMaisDistante,
            tituloMedia,
            tituloBaixa
        }, titulos);
    }
}
