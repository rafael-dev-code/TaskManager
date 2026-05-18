// Define as regras de validação para os parâmetros de consulta
// utilizados na listagem de tarefas, incluindo filtros e paginação.
using Application.Common;
using Application.DTOs;
using FluentValidation;

namespace Application.Validators;

public sealed class ValidadorConsultaListarTarefas : AbstractValidator<ConsultaListarTarefas>
{
    public ValidadorConsultaListarTarefas()
    {
        RuleFor(x => x.Pagina)
            .GreaterThan(0);

        RuleFor(x => x.TamanhoPagina)
            .InclusiveBetween(1, 1000);

        RuleFor(x => x.Status)
            .Must(x => string.IsNullOrWhiteSpace(x) || MapeadorEnumTarefa.TryParseStatus(x, out _))
            .WithMessage("Status deve ser um dos valores: pendente, em-andamento, concluida, cancelada.");

        RuleFor(x => x.Categoria)
            .MaximumLength(60);

        RuleFor(x => x.Busca)
            .MaximumLength(120);
    }
}