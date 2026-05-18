// Define regras de validação comuns para operações de tarefas,
// servindo como base para validadores específicos de criação e atualização.
using Application.Common;
using Application.DTOs;
using FluentValidation;

namespace Application.Validators;

public abstract class ValidadorRequisicaoTarefaBase<TRequisicao> : AbstractValidator<TRequisicao>
    where TRequisicao : IRequisicaoTarefa
{
    protected ValidadorRequisicaoTarefaBase()
    {
        RuleFor(x => x.Titulo)
            .NotEmpty()
            .MaximumLength(120);

        RuleFor(x => x.Descricao)
            .NotEmpty()
            .WithMessage("A descrição da tarefa é obrigatória.")
            .MaximumLength(2000);

        RuleFor(x => x.Categoria)
            .NotEmpty()
            .MaximumLength(60);

        RuleFor(x => x.Status)
            .Must(x => MapeadorEnumTarefa.TryParseStatus(x, out _))
            .WithMessage("Status deve ser um dos valores: pendente, em-andamento, concluida, cancelada.");

        RuleFor(x => x.Prioridade)
            .Must(x => MapeadorEnumTarefa.TryParsePriority(x, out _))
            .WithMessage("Prioridade deve ser um dos valores: baixa, media, alta.");

        RuleFor(x => x.DataVencimento)
            .NotEqual(default(DateTime));
    }
}