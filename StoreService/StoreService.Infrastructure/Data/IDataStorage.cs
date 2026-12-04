using StoreService.Infrastructure.Data.Dtos;

namespace StoreService.Infrastructure.Data;

internal interface IDataStorage
{
    StorageDto Load();
    void Save(StorageDto database);

    string SaveFile(Guid id, byte[] content);
    byte[] ReadFile(string storagePath);
}