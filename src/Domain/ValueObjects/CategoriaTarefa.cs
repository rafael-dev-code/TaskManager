// Value Object que representa a categoria de uma tarefa no domínio, 
// garantindo validação de regras de negócio e imutabilidade do valor.
namespace Domain.ValueObjects;

public sealed record CategoriaTarefa
{
    public const int MaxLength = 60;

    public string Value { get; }

    public CategoriaTarefa(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("A categoria da tarefa é obrigatória.", nameof(value));
        }

        if (value.Length > MaxLength)
        {
            throw new ArgumentException($"A categoria da tarefa não pode exceder {MaxLength} caracteres.", nameof(value));
        }

        Value = value.Trim();
    }

    public override string ToString() => Value;
}