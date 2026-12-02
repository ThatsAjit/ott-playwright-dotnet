using Anthropic;
using Anthropic.Models.Messages;

namespace StreamBoxTests.Support;

/// <summary>
/// Thin wrapper around the Anthropic C# SDK used by every AI feature of the framework.
/// <para>
/// The assistant is <b>online</b> only when AI_ENABLED is not "false" and an ANTHROPIC_API_KEY is present
/// in the environment. Otherwise it is <b>offline</b> and every caller falls back to a deterministic,
/// non-AI behaviour, so the suite still runs (and passes) on a machine or CI runner without a key.
/// </para>
/// </summary>
public static class AiAssistant
{
    private static readonly Lazy<AnthropicClient?> Client = new(Create);
    private static readonly object Gate = new();
    private static long _inputTokens;
    private static long _outputTokens;
    private static int _calls;

    public static string Model => Environment.GetEnvironmentVariable("AI_MODEL") is { Length: > 0 } m ? m : "claude-opus-5-5";

    public static bool IsOnline => Client.Value is not null;

    private static AnthropicClient? Create()
    {
        var enabled = !string.Equals(Environment.GetEnvironmentVariable("AI_ENABLED"), "false", StringComparison.OrdinalIgnoreCase);
        var key = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");
        if (!enabled || string.IsNullOrWhiteSpace(key))
        {
            TestContext.Progress.WriteLine($"AI assistance is OFFLINE (AI_ENABLED={(enabled ? "true" : "false")}, ANTHROPIC_API_KEY {(string.IsNullOrWhiteSpace(key) ? "missing" : "present")}). Falling back to heuristics.");
            return null;
        }
        TestContext.Progress.WriteLine($"AI assistance is ONLINE with model {Model}");
        return new AnthropicClient();
    }

    /// <summary>
    /// Sends one system + user prompt and returns the text of the reply, or null when offline or on any
    /// API error (callers always have a non-AI fallback, so the suite never fails because of the AI).
    /// </summary>
    public static async Task<string?> AskAsync(string system, string user, int maxTokens)
    {
        var client = Client.Value;
        if (client is null)
        {
            return null;
        }
        try
        {
            var response = await client.Messages.Create(new MessageCreateParams
            {
                Model = Model,
                MaxTokens = maxTokens,
                System = system,
                Messages = [new UserMessageParam { Content = user }],
            });
            var text = string.Concat(response.Content.Select(b => b.Value).OfType<TextBlock>().Select(t => t.Text)).Trim();
            lock (Gate)
            {
                _calls++;
                _inputTokens += response.Usage.InputTokens;
                _outputTokens += response.Usage.OutputTokens;
            }
            return text;
        }
        catch (Exception e)
        {
            TestContext.Progress.WriteLine($"Claude request failed, using fallback: {e.GetType().Name}: {e.Message}");
            return null;
        }
    }

    /// <summary>One-line usage summary for the report.</summary>
    public static string UsageSummary()
    {
        if (!IsOnline)
        {
            return "AI offline (no ANTHROPIC_API_KEY): heuristic fallbacks were used.";
        }
        lock (Gate)
        {
            return $"Claude {Model}: {_calls} call(s), {_inputTokens} input / {_outputTokens} output tokens";
        }
    }

    /// <summary>Strips a Markdown code fence if the model wrapped its answer in one.</summary>
    public static string Unfence(string text)
    {
        var t = text.Trim();
        if (t.StartsWith("```"))
        {
            var nl = t.IndexOf('\n');
            t = nl > 0 ? t[(nl + 1)..] : t[3..];
            if (t.EndsWith("```"))
            {
                t = t[..^3];
            }
        }
        return t.Trim();
    }
}
