namespace GatewayService.UseCases.Clients;

public sealed record AnalyzeResult(
    Guid Id,
    string Status,
    bool IsSuccess,
    string Details,
    DateTime CreatedAt);