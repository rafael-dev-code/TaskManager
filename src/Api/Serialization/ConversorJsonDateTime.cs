// Conversor JSON customizado para padronização de datas na API.
// Responsável por serializar e desserializar DateTime utilizando o formato definido pela aplicação (dd/MM/yyyy).
//
// Garante consistência no contrato da API, aceitando múltiplos formatos de entrada.
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Common;

namespace Api.Serialization;

public sealed class ConversorJsonDateTime : JsonConverter<DateTime>
{
    private static readonly string[] FormatosComSuporte =
    [
        ConstantesAplicacao.FormatoDataPadrao,
        "O"
    ];

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException("Formato de data invalido. Use dd/MM/aaaa.");
        }

        var textoData = reader.GetString();
        if (string.IsNullOrWhiteSpace(textoData))
        {
            throw new JsonException("A data nao pode ser vazia.");
        }

        // Converter usando formatos controlados pela aplicação
        if (DateTime.TryParseExact(
                textoData,
                FormatosComSuporte,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.RoundtripKind,
                out var data))
        {
            // Remove informação de fuso horário para manter consistência apenas na data.
            return DateTime.SpecifyKind(data.Date, DateTimeKind.Unspecified);
        }

        if (DateTime.TryParse(
                textoData,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.RoundtripKind,
                out data))
        {
            return DateTime.SpecifyKind(data.Date, DateTimeKind.Unspecified);
        }

        throw new JsonException("Formato de data invalido. Use dd/MM/aaaa.");
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.Date.ToString(ConstantesAplicacao.FormatoDataPadrao, CultureInfo.InvariantCulture));
    }
}
