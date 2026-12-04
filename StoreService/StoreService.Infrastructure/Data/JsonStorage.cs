using System.Text.Json;
using StoreService.Infrastructure.Data.Dtos;

namespace StoreService.Infrastructure.Data;

internal sealed class JsonStorage(string dataPath) : IDataStorage
{
    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };

    private readonly object locker = new();
    private readonly string jsonPath = Path.Combine(dataPath, "artifacts.json");
    private readonly string filesPath = Path.Combine(dataPath, "files");

    public StorageDto Load()
    {
        lock (locker)
        {
            if (!File.Exists(jsonPath))
            {
                return new StorageDto();
            }

            string json = File.ReadAllText(jsonPath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new StorageDto();
            }

            try
            {
                StorageDto dto = JsonSerializer.Deserialize<StorageDto>(json, SerializerOptions)
                                 ?? throw new InvalidDataException($"'{jsonPath}': file contains no data");

                dto.Artifacts ??= [];

                return dto;
            }
            catch (JsonException ex)
            {
                throw new ArgumentException($"'{jsonPath}': file is corrupted ({ex.Message})", ex);
            }
        }
    }

    public void Save(StorageDto database)
    {
        lock (locker)
        {
            Directory.CreateDirectory(dataPath);

            string json = JsonSerializer.Serialize(database, SerializerOptions);
            File.WriteAllText(jsonPath, json);
        }
    }

    public string SaveFile(Guid id, byte[] content)
    {
        Directory.CreateDirectory(filesPath);

        string path = Path.Combine(filesPath, id.ToString());
        File.WriteAllBytes(path, content);

        return path;
    }

    public byte[] ReadFile(string storagePath)
    {
        if (!File.Exists(storagePath))
        {
            throw new ArgumentException("File was not found on disk", nameof(storagePath));
        }

        return File.ReadAllBytes(storagePath);
    }
}