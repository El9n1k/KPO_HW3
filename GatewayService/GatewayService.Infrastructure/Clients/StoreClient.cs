using System.Net.Http.Headers;
using GatewayService.UseCases.Clients;

namespace GatewayService.Infrastructure.Clients;

internal sealed class StoreClient(HttpClient http) : IStoreClient
{
    public StoreFileResult SaveFile(string fileName, string contentType, byte[] content)
    {
        var fileContent = new ByteArrayContent(content);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        var form = new MultipartFormDataContent();
        form.Add(fileContent, "file", fileName);

        var request = new HttpRequestMessage(HttpMethod.Post, "/artifacts") { Content = form };

        return ResponseReader.Read<StoreFileResult>(http, request, "Store");
    }
}