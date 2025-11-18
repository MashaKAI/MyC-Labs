using DAL.Interfaces;
using DAL.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;
// РОЗБЕРИСЬ З ЦИМ 


namespace DAL.Providers
{
    public class PersonConverter : JsonConverter<BasePerson>
    {
        public override bool CanConvert(Type typeToConvert) =>
            typeof(BasePerson).IsAssignableFrom(typeToConvert);

        public override BasePerson Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var optionsWithoutThisConverter = new JsonSerializerOptions(options);

            optionsWithoutThisConverter.Converters.Remove(
                optionsWithoutThisConverter.Converters.First(c => c.GetType() == typeof(PersonConverter))
            );

            using (var jsonDoc = JsonDocument.ParseValue(ref reader))
            {
                var root = jsonDoc.RootElement;
                if (root.TryGetProperty("StudentCard", out _))
                {
                    return JsonSerializer.Deserialize<Student>(root.GetRawText(), optionsWithoutThisConverter)!;
                }
                if (root.TryGetProperty("LicenseNumber", out _))
                {
                    return JsonSerializer.Deserialize<TaxiDriver>(root.GetRawText(), optionsWithoutThisConverter)!;
                }
                if (root.TryGetProperty("Specialty", out _))
                {
                    return JsonSerializer.Deserialize<Acrobat>(root.GetRawText(), optionsWithoutThisConverter)!;
                }
                throw new NotSupportedException("Unknown Person type");
            }
        }

        public override void Write(Utf8JsonWriter writer, BasePerson value, JsonSerializerOptions options)
        {
            var optionsWithoutThisConverter = new JsonSerializerOptions(options);

            optionsWithoutThisConverter.Converters.Remove(
                optionsWithoutThisConverter.Converters.First(c => c.GetType() == typeof(PersonConverter))
            );

            JsonSerializer.Serialize(writer, (object)value, value.GetType(), optionsWithoutThisConverter);
        }
    }
}
