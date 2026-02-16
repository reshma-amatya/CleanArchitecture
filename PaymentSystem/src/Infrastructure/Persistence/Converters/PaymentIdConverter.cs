using Domain.PaymentService.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;

namespace Infrastructure.Persistence.Converters
{
    public class PaymentIdConverter : ValueConverter<PaymentId, Guid>
    {
        public PaymentIdConverter()
            : base(
                v => v.Value,
                v => new PaymentId(v))
        {
        }
    }

    public class DictionaryJsonConverter : ValueConverter<IDictionary<string, string>?, string>
    {
        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = false
        };
 
        public DictionaryJsonConverter()
            : base(
                v => JsonSerializer.Serialize(v ?? new Dictionary<string, string>(), SerializerOptions),
                v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, SerializerOptions) ?? 
                     new Dictionary<string, string>())
        {
        }
    }
    
}