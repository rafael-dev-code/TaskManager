// Classe personalizada utilizada em testes de integração da API, responsável por configurar 
// o ambiente de execução da aplicação e substituir a conexão com o banco de dados 
// por um arquivo SQLite temporário isolado por teste.
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Api.IntegrationTests;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private string? _databaseFilePath;

    public Task InitializeAsync()
    {
        _databaseFilePath = Path.Combine(Path.GetTempPath(), $"taskmanager-tests-{Guid.NewGuid():N}.db");
        return Task.CompletedTask;
    }

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();

        if (!string.IsNullOrWhiteSpace(_databaseFilePath) && File.Exists(_databaseFilePath))
        {
            File.Delete(_databaseFilePath);
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            var settings = new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = $"Data Source={_databaseFilePath}"
            };

            configBuilder.AddInMemoryCollection(settings);
        });
    }
}

