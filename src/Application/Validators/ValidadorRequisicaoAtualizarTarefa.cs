// Especializa o validador base para operações de atualização de tarefas.
// Mantém consistência nas validações e evita duplicação de regras.
using Application.DTOs;

namespace Application.Validators;

public sealed class ValidadorRequisicaoAtualizarTarefa : ValidadorRequisicaoTarefaBase<RequisicaoAtualizarTarefa>
{
    public ValidadorRequisicaoAtualizarTarefa() { }
}
