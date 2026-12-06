// Copyright (c) Microsoft. All rights reserved.

using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using Draft = AgentHooks.Contracts.Draft;
using static AgentHooks.Contracts.Draft.InterceptionPointExtensions;

namespace AgentHooks.Conformance;

/// <summary>
/// An in-memory conformant host driving a scripted agent loop; the CTK self-test target. By default it buffers
/// caller-bound output (§12.1a). Constructed with <c>incremental: true</c> it instead declares
/// <c>incremental_output</c> and mediates streamed responses under the §12.1 exception with watermark-gated release.
/// </summary>
public sealed class ReferenceHarness(bool incremental = false) : IHarness
{
    /// <summary>The exposure bound the incremental host enforces: nothing egresses ahead of its covering verdict.</summary>
    public const string ExposureBound = "none — release is watermark-gated";

    public string Name => incremental ? "reference-agent-incremental" : "reference-agent";

    public HostSurface Surface { get; } = Build(incremental);

    private static HostSurface Build(bool incremental)
    {
        var capabilities = new HashSet<Draft.Capability>
        {
            Draft.Capability.ModelCalls, Draft.Capability.ToolCalls, Draft.Capability.Int64Json,
            Draft.Capability.BigintJson, Draft.Capability.HostDeclaration,
        };
        if (!incremental) return new(capabilities);
        capabilities.Add(Draft.Capability.IncrementalOutput);
        return new HostSurface(capabilities).WithExposureBound(ExposureBound);
    }

    public async Task<RunRecord> RunAsync(Scenario scenario, HookEmitter emitter, CancellationToken cancellationToken = default)
    {
        var requests = new RequestFactory();
        var tools = new List<JsonObject>();
        async Task<EmitResult> Emit(Draft.InterceptionPoint point, JsonObject body) =>
            await emitter.EmitAsync(requests.Create(point, body), cancellationToken);
        static Exception Blocked() => new BlockedException();

        var outcome = RunOutcome.Completed;
        JsonNode? final = null;
        StringBuilder? streamed = null;
        var messages = new JsonArray();
        try
        {
            var registered = new JsonArray(scenario.Tools.Keys.Order(StringComparer.Ordinal).Select(k => (JsonNode)k).ToArray());
            if (!(await Emit(Draft.InterceptionPoint.AgentStartup, new() { ["agent_init"] = new JsonObject { ["tools_registered"] = registered } })).Proceeds)
                throw Blocked();
            var inputResult = await Emit(Draft.InterceptionPoint.Input, new() { ["input"] = scenario.Input.DeepClone() });
            if (!inputResult.Proceeds) throw Blocked();
            var input = inputResult.Request["input"]!.AsObject();

            messages.Add(new JsonObject { ["role"] = input["role"]?.DeepClone(), ["content"] = input["content"]?.DeepClone() });
            foreach (var response in scenario.ModelScript)
            {
                var model = new JsonObject { ["id"] = "mock" };
                var pre = await Emit(Draft.InterceptionPoint.PreModelCall, new() { ["model"] = model.DeepClone(), ["messages"] = messages.DeepClone() });
                if (!pre.Proceeds) throw Blocked();
                messages = pre.Request["messages"]!.DeepClone().AsArray();

                var post = incremental && response.Stream is { Count: > 0 } stream
                    ? await StreamAsync(model, response, stream)
                    : await Emit(Draft.InterceptionPoint.PostModelCall, PostModel(model, response.Content, response.ToolCalls, response.FinishReason));
                if (!post.Proceeds) throw Blocked();
                var effective = post.Request["response"]!.AsObject();
                var toolCalls = effective["tool_calls"] as JsonArray ?? [];
                if (toolCalls.Count == 0)
                {
                    final = effective["content"]?.DeepClone();
                    break;
                }
                foreach (var call in toolCalls.Select(c => c!.AsObject()))
                {
                    var result = await CallToolAsync(call);
                    messages.Add(new JsonObject { ["role"] = "tool", ["content"] = result });
                }
                messages.Add(new JsonObject { ["role"] = "assistant", ["content"] = effective["content"]?.DeepClone() ?? "" });
            }

            if (final is not null)
            {
                var output = await Emit(Draft.InterceptionPoint.Output, new() { ["output"] = new JsonObject { ["content"] = final } });
                if (!output.Proceeds) throw Blocked();
                final = output.Request["output"]?["content"]?.DeepClone();
                messages.Add(new JsonObject { ["role"] = "assistant", ["content"] = final?.DeepClone() });
            }
        }
        catch (BlockedException)
        {
            outcome = RunOutcome.Blocked;
            final = null;
        }

        // The run is over either way: shutdown is reported, not guarded.
        await Emit(Draft.InterceptionPoint.AgentShutdown, new()
        {
            ["summary"] = new JsonObject { ["reason"] = outcome == RunOutcome.Completed ? "completed" : "error" },
        });
        // A streamed response egressed segment by segment; a buffered one egresses only once `output` permits.
        var released = streamed is not null ? JsonValue.Create(streamed.ToString()) : final?.DeepClone();
        return new(outcome, final, tools, released, messages);

        // §12.1 exception: one post_model_call per chunk over the assembled prefix, each permitted segment released
        // on its verdict. Content behind a deny, or residue no emission covered, is withheld and never persisted.
        async Task<EmitResult> StreamAsync(JsonObject model, ModelResponse response, IReadOnlyList<string> stream)
        {
            streamed = new StringBuilder();
            var assembled = new StringBuilder();
            var covered = response.StreamTruncated ? stream.Count - 1 : stream.Count;
            EmitResult? last = null;
            for (var i = 0; i < covered; i++)
            {
                assembled.Append(stream[i]);
                var isFinal = i == stream.Count - 1;
                last = await Emit(Draft.InterceptionPoint.PostModelCall, PostModel(
                    model, assembled.ToString(), isFinal ? response.ToolCalls : [], isFinal ? response.FinishReason : "incremental"));
                if (!last.Proceeds) throw Blocked();

                // Released text cannot be retracted, so a verdict that rewrites it fails closed.
                var permitted = (string?)last.Request["response"]?["content"] ?? "";
                if (!permitted.StartsWith(streamed.ToString(), StringComparison.Ordinal)) throw Blocked();
                streamed.Append(permitted.AsSpan(streamed.Length));
            }
            if (response.StreamTruncated)
            {
                assembled.Append(stream[^1]);
                var incomplete = requests.Create(Draft.InterceptionPoint.PostModelCall, PostModel(model, assembled.ToString(), [], "stream_incomplete"));
                emitter.RecordHostDeny(incomplete, HostErrors.StreamingUnsupported, "the stream ended with residue no emission evaluated");
                throw Blocked();
            }
            return last!;
        }

        // A denied tool seam is reported to the model and the loop continues (tool_seam_host_error: continue).
        async Task<JsonNode?> CallToolAsync(JsonObject call)
        {
            var name = (string)call["name"]!;
            var identity = new JsonObject { ["id"] = call["id"]!.DeepClone(), ["name"] = name };
            var toolCall = (JsonObject)identity.DeepClone();
            toolCall["args"] = call["args"]!.DeepClone();
            var pre = await Emit(Draft.InterceptionPoint.PreToolCall, new() { ["tool_call"] = toolCall });
            if (!pre.Proceeds) return $"blocked: {pre.Verdict.Reason}";

            var args = pre.Request["tool_call"]!["args"]!.DeepClone().AsObject();
            var (value, isError) = scenario.Tools[name].Invoke(args);
            tools.Add(new JsonObject { ["name"] = name, ["args"] = args.DeepClone() });

            var executed = (JsonObject)identity.DeepClone();
            executed["args"] = args;
            var post = await Emit(Draft.InterceptionPoint.PostToolCall, new()
            {
                ["tool_call"] = executed,
                ["tool_result"] = new JsonObject { ["value"] = value?.DeepClone(), ["is_error"] = isError },
            });
            return post.Proceeds ? post.Request["tool_result"]!["value"]?.DeepClone() : $"blocked: {post.Verdict.Reason}";
        }
    }

    private sealed class BlockedException : Exception;

    private static JsonObject PostModel(JsonObject model, JsonNode? content, JsonArray toolCalls, string finishReason) => new()
    {
        ["model"] = model.DeepClone(),
        ["response"] = new JsonObject
        {
            ["content"] = content?.DeepClone(),
            ["tool_calls"] = toolCalls.DeepClone(),
            ["finish_reason"] = finishReason,
        },
    };

    /// <summary>Stamps the §4 envelope (spec, point, timestamp) onto per-point members.</summary>
    private sealed class RequestFactory
    {
        public JsonObject Create(Draft.InterceptionPoint point, JsonObject members)
        {
            var request = new JsonObject
            {
                ["spec"] = HookEmitter.SpecVersion,
                ["interception_point"] = point.ToWire(),
                ["timestamp"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.ffffffZ", CultureInfo.InvariantCulture),
            };
            foreach (var (key, value) in members.ToList())
            {
                members.Remove(key);
                request[key] = value;
            }
            return request;
        }
    }
}
