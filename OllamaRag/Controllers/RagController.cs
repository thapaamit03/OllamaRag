using Microsoft.AspNetCore.Mvc;
using OllamaRag.Services;

namespace OllamaRag.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RagController(IngestionService ingestionService,RagService ragService):ControllerBase
{
    public record AskQuestion(string Question);
    
    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(file.OpenReadStream());
        var count= await ingestionService.IngestAsync(await reader.ReadToEndAsync(cancellationToken),file.FileName,cancellationToken);
        return Ok(new {chunks=count});
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] AskQuestion request, CancellationToken cancellationToken)
    {
        return Ok(await ragService.AskQuestion(request.Question, cancellationToken));
    }
    
}