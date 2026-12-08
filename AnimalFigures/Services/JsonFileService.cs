using System.Text.Json;

namespace AnimalFigures.Services
{
    public class JsonFileService<T>
    {
        public void Save(T[] items, string fileName)
        {
            string json = JsonSerializer.Serialize(items,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(fileName, json);
        }

        public T[] Load(string fileName)
        {
            string json = File.ReadAllText(fileName);

            return JsonSerializer.Deserialize<T[]>(json)!;
        }
    }
}