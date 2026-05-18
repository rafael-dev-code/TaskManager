// Converter valores de entrada para enums do domínio e mapear enums para valores padronizados da API.
// Garantir desacoplamento entre o domínio e o contrato externo,
// aceitando variações de entrada e mantendo consistência na saída.
using Domain.Enums;
using DomainStatusTarefa = Domain.Enums.StatusTarefa;

namespace Application.Common;

public static class MapeadorEnumTarefa
{
    public static bool TryParseStatus(string? valorBruto, out DomainStatusTarefa statusTarefa)
    {
        statusTarefa = DomainStatusTarefa.Pending;

        if (string.IsNullOrWhiteSpace(valorBruto))
        {
            return false;
        }

        // Aceita variantes de entrada, mas sempre converte para enum canonico.
        var valorNormalizado = valorBruto.Trim().ToLowerInvariant();

        statusTarefa = valorNormalizado switch
        {
            "pendente" => DomainStatusTarefa.Pending,
            "em-andamento" => DomainStatusTarefa.InProgress,
            "emandamento" => DomainStatusTarefa.InProgress,
            "concluida" => DomainStatusTarefa.Done,
            "cancelada" => DomainStatusTarefa.Cancelled,
            _ => statusTarefa
        };

        return valorNormalizado is "pendente" or "em-andamento" or "emandamento" or "concluida" or "cancelada";
    }

    public static bool TryParsePriority(string? valorBruto, out PrioridadeTarefa prioridadeTarefa)
    {
        prioridadeTarefa = PrioridadeTarefa.Medium;

        if (string.IsNullOrWhiteSpace(valorBruto))
        {
            return false;
        }

        var valorNormalizado = valorBruto.Trim().ToLowerInvariant();

        prioridadeTarefa = valorNormalizado switch
        {
            "baixa" => PrioridadeTarefa.Low,
            "media" => PrioridadeTarefa.Medium,
            "alta" => PrioridadeTarefa.High,
            _ => prioridadeTarefa
        };

        return valorNormalizado is "baixa" or "media" or "alta";
    }

    public static string ToApiValue(DomainStatusTarefa statusTarefa)
    {
        // Garante saida consistente no contrato JSON.
        return statusTarefa switch
        {
            DomainStatusTarefa.Pending => "pendente",
            DomainStatusTarefa.InProgress => "em-andamento",
            DomainStatusTarefa.Done => "concluida",
            DomainStatusTarefa.Cancelled => "cancelada",
            _ => "pendente"
        };
    }

    public static string ToApiValue(PrioridadeTarefa prioridadeTarefa)
    {
        // Garante saida consistente no contrato JSON.
        return prioridadeTarefa switch
        {
            PrioridadeTarefa.Low => "baixa",
            PrioridadeTarefa.Medium => "media",
            PrioridadeTarefa.High => "alta",
            _ => "media"
        };
    }
}

