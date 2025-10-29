#nullable enable

using DeepSeekChatExtension.Models;
using Microsoft.VisualStudio.Shell;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;

namespace DeepSeekChatExtension.Services
{
    public class DeepSeekService
    {
        private readonly HttpClient _httpClient;
        private string _apiKey;
        private const string BaseUrl = "https://api.deepseek.com/v1";

        // Use source generation for maximum performance
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = false,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver()
        };

        public DeepSeekService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(60);
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "DeepSeek-VS-Extension/1.0");
        }

        public void SetApiKey(string apiKey)
        {
            _apiKey = apiKey;

            if (string.IsNullOrEmpty(_apiKey))
            {
                _httpClient.DefaultRequestHeaders.Remove("Authorization");
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Remove("Authorization");
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            }
        }

        public async Task<DeepSeekChatResponse> SendChatMessageAsync(List<Models.ChatMessage> messages, string model = "deepseek-chat", bool stream = false)
        {
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();

            if (string.IsNullOrEmpty(_apiKey))
            {
                throw new InvalidOperationException("API key is not set. Please configure your DeepSeek API key in settings.");
            }

            var request = new DeepSeekChatRequest
            {
                Model = model,
                Messages = messages,
                Stream = stream,
                Temperature = 0.7,
                MaxTokens = 4096
            };

            // Using latest JsonSerializer features
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                using var response = await _httpClient.PostAsync($"{BaseUrl}/chat/completions", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    // Enhanced error handling with System.Text.Json 9.0 features
                    try
                    {
                        var errorResponse = JsonSerializer.Deserialize<ApiErrorResponse>(responseContent, _jsonOptions);
                        var errorMessage = errorResponse?.Error?.Message ?? responseContent;
                        throw new HttpRequestException($"DeepSeek API Error ({(int)response.StatusCode}): {errorMessage}");
                    }
                    catch (JsonException)
                    {
                        throw new HttpRequestException($"HTTP Error ({(int)response.StatusCode}): {responseContent}");
                    }
                }

                var chatResponse = JsonSerializer.Deserialize<DeepSeekChatResponse>(responseContent, _jsonOptions);

                if (chatResponse?.Choices == null || chatResponse.Choices.Count == 0)
                {
                    throw new InvalidOperationException("No response choices returned from API");
                }

                return chatResponse;
            }
            catch (TaskCanceledException) when (_httpClient.Timeout != Timeout.InfiniteTimeSpan)
            {
                // FIXED: Use TimeSpan comparison instead of HasValue
                throw new TimeoutException($"The request timed out after {_httpClient.Timeout.TotalSeconds} seconds. Please try again.");
            }
            catch (HttpRequestException ex)
            {
                throw new HttpRequestException($"Network error: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Failed to parse API response: {ex.Message}", ex);
            }
        }

        public async Task<bool> ValidateApiKeyAsync(string? apiKey = null)
        {
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();

            var testApiKey = apiKey ?? _apiKey;
            if (string.IsNullOrEmpty(testApiKey))
            {
                return false;
            }

            string originalKey = _apiKey;
            try
            {
                SetApiKey(testApiKey);

                using var request = new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}/models");
                using var response = await _httpClient.SendAsync(request);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                return false;
            }
            finally
            {
                // Always restore original key
                SetApiKey(originalKey);
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}