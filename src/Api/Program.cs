// Configurar os serviços (injeção de dependência),
// requisições HTTP e os middlewares da API.
// Realizar a composição das camadas (Application, Infra).
// Aplicar migrations automaticamente na inicialização.
using Bootstrapper.DependencyInjection;
using Asp.Versioning;
using Api.Middlewares;
using Api.Serialization;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;

using Infra.Persistence;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplicationLayer()
    .AddInfraLayer(builder.Configuration);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Define conversor customizado para padronização de datas no contrato da API
        options.JsonSerializerOptions.Converters.Add(new ConversorJsonDateTime());
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuração de versionamento da API (v1 como padrão)
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

// Política de CORS para permitir comunicação com o frontend local
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendLocalhost4200", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Garante que o schema esteja atualizado ao iniciar a aplicacao.
using (var scope = app.Services.CreateScope())
{
    var contextoBanco = scope.ServiceProvider.GetRequiredService<ContextoBancoTarefas>();
    contextoBanco.Database.Migrate();
}

// Configuracao de ambiente para desenvolvimento, com Swagger habilitado.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware global para padronizar o payload de erro da API.
app.UseMiddleware<MiddlewareExcecaoGlobal>();

app.UseHttpsRedirection();
app.UseCors("FrontendLocalhost4200");

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program;

