// Definir o contrato para exportacao de tarefas no formato Excel.
// Abstrai a geracao do arquivo, permitindo diferentes implementações.
// Mantém a camada de aplicacao desacoplada de detalhes de infraestrutura.
using Application.DTOs;

namespace Application.Interfaces;

public interface IServicoExportacaoTarefasExcel
{
    byte[] Exportar(IReadOnlyCollection<TarefaDto> tarefas);
}
