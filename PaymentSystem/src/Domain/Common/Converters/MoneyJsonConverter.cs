using Domain.PaymentService.ValueObjects;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Domain.Common.Converters
{
    public class MoneyJsonConverter : JsonConverter<Money>
    {
        public override Money Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            decimal amount = 0;
            string currency = string.Empty;

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    break;
                }

                if (reader.TokenType == JsonTokenType.PropertyName)
                {
                    var propertyName = reader.GetString();
                    reader.Read();

                    switch (propertyName?.ToLowerInvariant())
                    {
                        case "amount":
                            amount = reader.GetDecimal();
                            break;
                        case "currency":
                            currency = reader.GetString() ?? string.Empty;
                            break;
                    }
                }
            }

            return new Money(amount, currency);
        }

        public override void Write(
            Utf8JsonWriter writer,
            Money value,
            JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteNumber("amount", value.Amount);
            writer.WriteString("currency", value.Currency);
            writer.WriteEndObject();
        }

    }
}
