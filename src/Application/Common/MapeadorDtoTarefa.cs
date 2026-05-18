// Mapeia a entidade de domínio ItemTarefa para o DTO TarefaDto exposto pela API.
//
// Garantir o desacoplamento entre o modelo de domínio e o contrato da aplicação,
// incluindo a conversão de enums para valores compatíveis com a API.
using Application.DTOs;
using Domain.Entities;

namespace Application.Common;

public static class MapeadorDtoTarefa
{
    public static TarefaDto ToDto(ItemTarefa tarefa)
    {
        return new TarefaDto
        {
            Id = tarefa.Id,
            Titulo = tarefa.Titulo,
            Descricao = tarefa.Descricao,
            Status = MapeadorEnumTarefa.ToApiValue(tarefa.Status),
            Categoria = tarefa.Categoria,
            Prioridade = MapeadorEnumTarefa.ToApiValue(tarefa.Prioridade),
            DataVencimento = tarefa.DataVencimento,
            CriadoEm = tarefa.CriadoEm
        };
    }
}
