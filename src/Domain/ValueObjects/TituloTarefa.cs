// Value Object que representa o título de uma tarefa no domínio, 
// garantindo validação de regras de negócio e imutabilidade do valor.
namespace Domain.ValueObjects;

public sealed record TituloTarefa
{
    public const int MaxLength = 120;

    public string Value { get; }

    public TituloTarefa(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("O título da tarefa é obrigatório.", nameof(value));
        }

        if (value.Length > MaxLength)
        {
            throw new ArgumentException($"O título da tarefa não pode exceder {MaxLength} caracteres.", nameof(value));
        }

        Value = value.Trim();
    }

    public override string ToString() => Value;
}
