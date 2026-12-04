namespace GatewayService.UseCases.Clients;

public sealed record StoreFileResult(Guid Id, string FileName, long SizeBytes);