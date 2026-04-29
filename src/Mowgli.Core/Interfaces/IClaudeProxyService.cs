namespace Mowgli.Core.Interfaces;

public record ClaudeMessage(string Role, string Content);

public interface IClaudeProxyService
{
    Task<object> SendMessagesAsync(List<ClaudeMessage> messages, int? maxTokens);
}
