namespace GatewayService.UseCases.Clients;

public interface IStoreClient
{
    StoreFileResult SaveFile(string fileName, string contentType, byte[] content);
}