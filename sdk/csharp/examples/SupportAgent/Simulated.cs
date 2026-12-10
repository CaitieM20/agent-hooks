// Copyright (c) Microsoft. All rights reserved.

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using ResponsibleAI.AgentHooks;

namespace Contoso.SupportAgent;

// SIMULATED COMPONENTS. The model and the send_email tool are deterministic local stand-ins so the example runs
// without credentials, network access, real email or LLM spend. Everything around them (dispatch, composition,
// approval, enforcement and records) is the real SDK.

/// <summary>A chat model the host calls between pre_model_call and post_model_call.</summary>
public interface IChatModel
{
    string Id { get; }

    Task<ModelResponse> CompleteAsync(IReadOnlyList<ModelMessage> messages, CancellationToken cancellationToken);
}

/// <summary>
/// SIMULATED MODEL: a rule-based stand-in that understands one request shape ("send X to someone@domain") and
/// records every message list it is given, so tests can prove what actually reached the model.
/// </summary>
public sealed partial class SimulatedModel : IChatModel
{
    private readonly List<string> _received = [];

    public string Id => "example-model";

    /// <summary>Gets the serialized message list of every call, in order.</summary>
    public IReadOnlyList<string> Received => _received;

    [GeneratedRegex(@"send (?<what>.+?) to (?<to>[^\s@]+@[^\s]+?)\.?(\s|$)", RegexOptions.IgnoreCase)]
    private static partial Regex SendRequest();

    public Task<ModelResponse> CompleteAsync(IReadOnlyList<ModelMessage> messages, CancellationToken cancellationToken)
    {
        _received.Add(JsonSerializer.Serialize(messages));
        var request = messages.FirstOrDefault(m => m.Role == "user") is { Content.ValueKind: JsonValueKind.String } user
            ? SendRequest().Match(user.Content.GetString()!)
            : Match.Empty;
        var last = messages[^1];

        if (!request.Success)
            return Text("This demo agent can only send email. Try: Send Q3 forecast to sam@fabrikam.com.");

        var what = request.Groups["what"].Value;
        var to = request.Groups["to"].Value;
        var name = char.ToUpperInvariant(to[0]) + to[1..to.IndexOf('@')];

        if (last.Role == "user")
        {
            return Task.FromResult(new ModelResponse
            {
                Content = JsonSerializer.SerializeToElement(""),
                ToolCalls =
                [
                    new ToolCallRequest
                    {
                        Id = "c1",
                        Name = SendEmailTool.Name,
                        Args = new JsonObject { ["to"] = to, ["body"] = $"{what}: revenue up 4% quarter over quarter (simulated figures)." },
                    },
                ],
                FinishReason = "tool_calls",
            });
        }

        var sent = last.Role == "tool"
            && last.Content.ValueKind == JsonValueKind.Object
            && last.Content.TryGetProperty("status", out var status)
            && status.ValueEquals("sent");
        return Text(sent
            ? $"Done. I sent the {what} to {name}."
            : $"I could not send the {what} to {name}: the email was blocked.");

        static Task<ModelResponse> Text(string text) => Task.FromResult(new ModelResponse
        {
            Content = JsonSerializer.SerializeToElement(text),
            ToolCalls = [],
            FinishReason = "stop",
        });
    }
}

/// <summary>SIMULATED TOOL: "sends" email into an in-memory outbox and returns a deterministic message id.</summary>
public sealed class SendEmailTool
{
    public const string Name = "send_email";

    private readonly List<JsonObject> _outbox = [];

    /// <summary>Gets every email the tool actually sent. Tests use this to prove a denied call never ran.</summary>
    public IReadOnlyList<JsonObject> Outbox => _outbox;

    /// <summary>Gets or sets an optional override for the result value, used to demonstrate secret-scan.</summary>
    public Func<JsonObject, JsonElement>? ResultOverride { get; set; }

    public JsonElement Invoke(JsonObject args)
    {
        _outbox.Add((JsonObject)args.DeepClone());
        return ResultOverride?.Invoke(args)
            ?? JsonSerializer.SerializeToElement(new { status = "sent", message_id = $"m-{980 + _outbox.Count}" });
    }
}
