using AnalyzeService.Infrastructure.Data.Dtos;

namespace AnalyzeService.Infrastructure.Data;

internal interface IDataStorage
{
    StorageReportDto Load();

    void Save(StorageReportDto storage);
}