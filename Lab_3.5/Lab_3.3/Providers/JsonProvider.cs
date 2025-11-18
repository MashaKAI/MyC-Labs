using System.Text.Json;
// РОЗБЕРИСЬ З ЦИМ (БУДЕ ПИТАТЬ)

namespace DAL.Providers
{
    public class JsonProvider<T> : DataProvider<T>
    {
        public override void Serialize(string filePath, List<T> data)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                // Додаємо підтримку поліморфізму
                Converters = { new PersonConverter() }
            };
            var json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, json);
        }

        public override List<T> Deserialize(string filePath)
        {
            var options = new JsonSerializerOptions
            {
                // Додаємо підтримку поліморфізму
                Converters = { new PersonConverter() }
            };
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<T>>(json, options);
        }
    }
}