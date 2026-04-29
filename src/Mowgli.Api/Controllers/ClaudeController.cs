using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mowgli.Core.Interfaces;

namespace Mowgli.Api.Controllers;

[ApiController]
[Route("api/claude")]
[Authorize]
public class ClaudeController : ControllerBase
{
    private readonly IClaudeProxyService _claude;

    public ClaudeController(IClaudeProxyService claude) => _claude = claude;

    [HttpPost("messages")]
    public async Task<IActionResult> Messages([FromBody] ClaudeMessagesRequest request)
    {
        var result = await _claude.SendMessagesAsync(request.Messages, request.MaxTokens);
        return Ok(result);
    }
}

public record ClaudeMessagesRequest(
    List<ClaudeMessage> Messages,
    int? MaxTokens = null);
