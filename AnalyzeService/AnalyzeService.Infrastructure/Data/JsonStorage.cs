using System.Text.Json;
using AnalyzeService.Infrastructure.Data.Dtos;

namespace AnalyzeService.Infrastructure.Data;

internal sealed class JsonStorage(string dataPath) : IDataStorage
{
    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };

    // Путь к папке берется из настроек (Storage:DataPath), файл называется reports.json
    private readonly string filePath = Path.Combine(dataPath, "reports.json");
    private readonly object locker = new();

    public StorageReportDto Load()
    {
        lock (locker)
        {
            if (!File.Exists(filePath))
            {
                return new StorageReportDto([]);
            }

            var json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new StorageReportDto([]);
            }

            try
            {
                var storage = JsonSerializer.Deserialize<StorageReportDto>(json, SerializerOptions);
                return storage ?? new StorageReportDto([]);
            }
            catch (JsonException)
            {
                return new StorageReportDto([]);
            }
        }
    }

    public void Save(StorageReportDto storage)
    {
        lock (locker)
        {
            Directory.CreateDirectory(dataPath);

            var json = JsonSerializer.Serialize(storage, SerializerOptions);
            File.WriteAllText(filePath, json);
        }
    }
}