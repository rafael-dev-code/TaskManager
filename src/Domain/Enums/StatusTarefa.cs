// Representa os estados possíveis de uma tarefa no domínio,
// controlando seu ciclo de vida desde a criação até a conclusão ou cancelamento.
// Valores ordenados para permitir comparações e ordenação por prioridade.
namespace Domain.Enums;

public enum StatusTarefa
{
    Pending = 1,
    InProgress = 2,
    Done = 3,
    Cancelled = 4
}
