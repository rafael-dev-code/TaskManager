// Define o contrato base para requisições relacionadas a tarefas.
// Garante consistência e evita duplicação de propriedades entre 
// diferentes DTOs de entrada (criação e atualização)
namespace Application.DTOs;

public interface IRequisicaoTarefa
{
    string Titulo { get; }
    string Descricao { get; }
    string Status { get; }
    string Categoria { get; }
    string Prioridade { get; }
    DateTime DataVencimento { get; }
}
