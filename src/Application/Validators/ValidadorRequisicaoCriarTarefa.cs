// Especializa o validador base para operações de criação de tarefas.
// Garante consistência nas validações e evita duplicação de regras
// entre diferentes fluxos da aplicação.
using Application.DTOs;

namespace Application.Validators;

public sealed class ValidadorRequisicaoCriarTarefa : ValidadorRequisicaoTarefaBase<RequisicaoCriarTarefa>
{
    public ValidadorRequisicaoCriarTarefa() { }
}