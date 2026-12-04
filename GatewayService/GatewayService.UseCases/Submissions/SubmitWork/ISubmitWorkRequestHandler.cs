namespace GatewayService.UseCases.Submissions.SubmitWork;

public interface ISubmitWorkRequestHandler
{
    SubmitWorkResponse Handle(SubmitWorkRequest request);
}