// Centraliza a configuração de injeção de dependência da aplicação,
// registrando casos de uso, validadores, repositórios e serviços de infraestrutura.
// Setup em camadas (Application e Infra).
using Application.DTOs;
using Application.Interfaces;
using Application.UseCases.Categories;
using Application.UseCases.Export;
using Application.UseCases.Tasks;
using Application.Validators;
using Domain.Interfaces;
using FluentValidation;
using Infra.Persistence;
using Infra.Repositories;
using Infra.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bootstrapper.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
    {
        // Registro automático de todos os validators do assembly Application.
        services.AddValidatorsFromAssemblyContaining<ValidadorRequisicaoCriarTarefa>();

        services.AddScoped<ListarTarefasCasoDeUso>();
        services.AddScoped<ObterTarefaPorIdCasoDeUso>();
        services.AddScoped<CriarTarefaCasoDeUso>();
        services.AddScoped<AtualizarTarefaCasoDeUso>();
        services.AddScoped<ExcluirTarefaCasoDeUso>();
        services.AddScoped<ListarCategoriasCasoDeUso>();
        services.AddScoped<ExportarTarefasCsvCasoDeUso>();
        services.AddScoped<ExportarTarefasPdfCasoDeUso>();
        services.AddScoped<ExportarTarefasExcelCasoDeUso>();

        return services;
    }

    public static IServiceCollection AddInfraLayer(this IServiceCollection services, IConfiguration configuration)
    {
        var cadeiaConexao = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=taskmanager.db";

        services.AddDbContext<ContextoBancoTarefas>(options => options.UseSqlite(cadeiaConexao));

        services.AddScoped<IRepositorioTarefas, RepositorioTarefas>();
        services.AddScoped<IRepositorioCategorias, RepositorioCategorias>();
        services.AddScoped<IServicoExportacaoTarefasCsv, ServicoExportacaoTarefasCsv>();
        services.AddScoped<IServicoExportacaoTarefasPdf, ServicoExportacaoTarefasPdf>();
        services.AddScoped<IServicoExportacaoTarefasExcel, ServicoExportacaoTarefasExcel>();

        return services;
    }
}

