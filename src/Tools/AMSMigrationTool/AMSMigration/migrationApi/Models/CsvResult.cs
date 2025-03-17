using Microsoft.AspNetCore.Mvc;
using System.Text;

public class CsvResult : IActionResult
{
    private readonly List<string[]> _data;
    private readonly string _fileName;

    public CsvResult(List<string[]> data, string fileName)
    {
        _data = data;
        _fileName = fileName;
    }

    public async Task ExecuteResultAsync(ActionContext context)
    {
        // Build CSV content
        var sb = new StringBuilder();
        foreach (var row in _data)
        {
            sb.AppendLine(string.Join(",", row));
        }

        using (var memoryStream = new MemoryStream())
        {
            using (var writer = new StreamWriter(memoryStream, Encoding.UTF8, 1024, true))
            {
                await writer.WriteAsync(sb.ToString());
                await writer.FlushAsync();
                memoryStream.Position = 0;

                // Set response headers
                context.HttpContext.Response.Headers.Add("Content-Disposition", $"attachment; filename={_fileName}");
                context.HttpContext.Response.ContentType = "text/csv";

                // Copy the content of the memory stream to the response body
                await memoryStream.CopyToAsync(context.HttpContext.Response.Body);
            }
        }
    }
}
