#nullable enable

using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace DeepSeekChatExtension.Models
{
    public class DeepSeekChatRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = "deepseek-chat";

        [JsonPropertyName("messages")]
        public List<ChatMessage> Messages { get; set; } = new();

        [JsonPropertyName("stream")]
        public bool Stream { get; set; } = false;

        [JsonPropertyName("temperature")]
        public double? Temperature { get; set; } = 0.7;

        [JsonPropertyName("top_p")]
        public double? TopP { get; set; } = 1.0;

        [JsonPropertyName("max_tokens")]
        public int? MaxTokens { get; set; } = 4096;

        [JsonPropertyName("frequency_penalty")]
        public double? FrequencyPenalty { get; set; } = 0.0;

        [JsonPropertyName("presence_penalty")]
        public double? PresencePenalty { get; set; } = 0.0;

        [JsonPropertyName("stop")]
        public List<string>? Stop { get; set; }

        [JsonPropertyName("logprobs")]
        public bool? Logprobs { get; set; } = false;

        [JsonPropertyName("top_logprobs")]
        public int? TopLogprobs { get; set; }
    }

    public class ChatMessage
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = string.Empty; // "system", "user", "assistant"

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        public ChatMessage() { }

        public ChatMessage(string role, string content, string? name = null)
        {
            Role = role;
            Content = content;
            Name = name;
        }
    }

    public class DeepSeekChatResponse
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("object")]
        public string Object { get; set; } = string.Empty;

        [JsonPropertyName("created")]
        public long Created { get; set; }

        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("choices")]
        public List<ChatChoice> Choices { get; set; } = new();

        [JsonPropertyName("usage")]
        public TokenUsage Usage { get; set; } = new();

        [JsonPropertyName("system_fingerprint")]
        public string? SystemFingerprint { get; set; }
    }

    public class ChatChoice
    {
        [JsonPropertyName("index")]
        public int Index { get; set; }

        [JsonPropertyName("message")]
        public ChatMessage Message { get; set; } = new();

        [JsonPropertyName("finish_reason")]
        public string? FinishReason { get; set; } // "stop", "length", "content_filter", "tool_calls"

        [JsonPropertyName("logprobs")]
        public object? Logprobs { get; set; }
    }

    public class TokenUsage
    {
        [JsonPropertyName("prompt_tokens")]
        public int PromptTokens { get; set; }

        [JsonPropertyName("completion_tokens")]
        public int CompletionTokens { get; set; }

        [JsonPropertyName("total_tokens")]
        public int TotalTokens { get; set; }
    }

    public class ApiErrorResponse
    {
        [JsonPropertyName("error")]
        public ErrorInfo Error { get; set; } = new();
    }

    public class ErrorInfo
    {
        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("param")]
        public string? Param { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;
    }

    // Models for streaming responses
    public class DeepSeekChatStreamResponse
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("object")]
        public string Object { get; set; } = string.Empty;

        [JsonPropertyName("created")]
        public long Created { get; set; }

        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("choices")]
        public List<StreamChoice> Choices { get; set; } = new();

        [JsonPropertyName("usage")]
        public TokenUsage? Usage { get; set; }
    }

    public class StreamChoice
    {
        [JsonPropertyName("index")]
        public int Index { get; set; }

        [JsonPropertyName("delta")]
        public ChatMessage Delta { get; set; } = new();

        [JsonPropertyName("finish_reason")]
        public string? FinishReason { get; set; }

        [JsonPropertyName("logprobs")]
        public object? Logprobs { get; set; }
    }

    // Model information response
    public class ModelListResponse
    {
        [JsonPropertyName("object")]
        public string Object { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public List<ModelData> Data { get; set; } = new();
    }

    public class ModelData
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("object")]
        public string Object { get; set; } = string.Empty;

        [JsonPropertyName("created")]
        public long Created { get; set; }

        [JsonPropertyName("owned_by")]
        public string OwnedBy { get; set; } = string.Empty;

        [JsonPropertyName("permission")]
        public List<ModelPermission> Permission { get; set; } = new();

        [JsonPropertyName("root")]
        public string? Root { get; set; }

        [JsonPropertyName("parent")]
        public string? Parent { get; set; }
    }

    public class ModelPermission
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("object")]
        public string Object { get; set; } = string.Empty;

        [JsonPropertyName("created")]
        public long Created { get; set; }

        [JsonPropertyName("allow_create_engine")]
        public bool AllowCreateEngine { get; set; }

        [JsonPropertyName("allow_sampling")]
        public bool AllowSampling { get; set; }

        [JsonPropertyName("allow_logprobs")]
        public bool AllowLogprobs { get; set; }

        [JsonPropertyName("allow_search_indices")]
        public bool AllowSearchIndices { get; set; }

        [JsonPropertyName("allow_view")]
        public bool AllowView { get; set; }

        [JsonPropertyName("allow_fine_tuning")]
        public bool AllowFineTuning { get; set; }

        [JsonPropertyName("organization")]
        public string Organization { get; set; } = string.Empty;

        [JsonPropertyName("group")]
        public string? Group { get; set; }

        [JsonPropertyName("is_blocking")]
        public bool IsBlocking { get; set; }
    }

    // Extension methods for convenience (C# 12 style)
    public static class ModelExtensions
    {
        public static bool IsSuccessful(this DeepSeekChatResponse response) =>
            response?.Choices?.Count > 0 &&
            !string.IsNullOrEmpty(response.Choices[0].Message.Content);

        public static string GetContent(this DeepSeekChatResponse response) =>
            response?.Choices?.FirstOrDefault()?.Message.Content ?? string.Empty;

        public static bool IsStreamingChunk(this DeepSeekChatStreamResponse response) =>
            response?.Choices?.Count > 0 &&
            (!string.IsNullOrEmpty(response.Choices[0].Delta.Content) ||
             !string.IsNullOrEmpty(response.Choices[0].FinishReason));

        public static string GetDeltaContent(this DeepSeekChatStreamResponse response) =>
            response?.Choices?.FirstOrDefault()?.Delta.Content ?? string.Empty;
    }
}