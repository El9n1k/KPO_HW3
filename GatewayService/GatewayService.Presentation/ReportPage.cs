using System.Net;
using System.Text;
using GatewayService.UseCases.Reports.GetReportsByAssignment;

namespace GatewayService.Presentation;

public static class ReportPage
{
    public static string Build(GetReportsByAssignmentResponse response)
    {
        var total = response.Reports.Count;
        var successCount = response.Reports.Count(r => r.IsSuccess);
        var assignmentId = WebUtility.HtmlEncode(response.AssignmentId);

        var html = new StringBuilder();

        html.AppendLine("<!DOCTYPE html>");
        html.AppendLine("<html><head><meta charset=\"utf-8\"><title>ВышBuild</title>");
        html.AppendLine("<style>");
        html.AppendLine("body { font-family: Arial, sans-serif; max-width: 700px; margin: 30px auto; }");
        html.AppendLine(".card { border: 1px solid #ccc; border-left: 8px solid gray; padding: 10px; margin: 10px 0; }");
        html.AppendLine(".ok { border-left-color: green; background: #eaf7ea; }");
        html.AppendLine(".fail { border-left-color: red; background: #fdecec; }");
        html.AppendLine("</style></head><body>");

        html.AppendLine($"<h1>ВышBuild: {assignmentId}</h1>");
        html.AppendLine($"<p>Всего сдач: {total}, успешных: {successCount}, неуспешных: {total - successCount}</p>");

        if (total > 0 && successCount == total)
        {
            html.AppendLine("<p><b>Если зелёное — можно спать</b></p>");
        }

        if (total == 0)
        {
            html.AppendLine("<p>Сдач по этому заданию пока нет</p>");
        }

        foreach (var report in response.Reports)
        {
            var cssClass = report.IsSuccess ? "ok" : "fail";
            var title = report.IsSuccess ? "Билд зелёный" : "Билд красный";
            var student = WebUtility.HtmlEncode(report.StudentName);
            var details = WebUtility.HtmlEncode(report.Details);
            var date = report.SubmittedAt.ToString("yyyy-MM-dd HH:mm") + " UTC";

            html.AppendLine($"<div class=\"card {cssClass}\">");
            html.AppendLine($"<b>{title}</b><br>");
            html.AppendLine($"Студент: {student}<br>");
            html.AppendLine($"Сдано: {date}<br>");
            html.AppendLine($"Детали: {details}<br>");
            html.AppendLine($"Артефакт: {report.ArtifactId}");
            html.AppendLine("</div>");
        }

        html.AppendLine("</body></html>");

        return html.ToString();
    }
}