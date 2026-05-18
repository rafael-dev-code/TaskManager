// Centralizar constantes utilizadas na camada de aplicação,
// como formatos padrão e mensagens de negócio.
// Evita duplicação de valores fixos e garante consistência.
namespace Application.Common;

public static class ConstantesAplicacao
{
    public const string FormatoDataPadrao = "dd/MM/yyyy";
    public const string MensagemTituloDuplicado = "Ja existe uma tarefa com este titulo.";
    public const string MensagemNenhumaTarefaParaExportar = "Nao ha tarefas para exportar com os filtros informados.";
}
