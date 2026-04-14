//using Admin_Dash.Models;
using Admin_Dash.Models;
using Admin_Dash.Services.Abstraction;
using Application.Features.Authanttication.Common;
using System.Net.Http.Json;

namespace Admin_Dash.Services.Implementtation
{
    public class PostamApiService : IPostamApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PostamApiService> _logger;

        public PostamApiService(HttpClient httpClient, ILogger<PostamApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ApiResult<List<UserDto>>> GetAllClientsAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all clients from API at {BaseUrl}", _httpClient.BaseAddress);
                
                var response = await _httpClient.GetAsync("/api/Auth/All-Clients");
                
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ApiResult<List<UserDto>>>();
                    
                    if (result != null)
                    {
                        _logger.LogInformation("Successfully fetched {Count} clients", result.Value?.Count ?? 0);
                        return result;
                    }
                }
                
                _logger.LogWarning("Failed to fetch clients. Status: {Status}", response.StatusCode);
                return new ApiResult<List<UserDto>>
                {
                    IsSuccess = false,
                    Errors = new List<ApiError>
                    {
                        new ApiError
                        {
                            Code = "API_ERROR",
                            Description = $"Failed to fetch clients. Status: {response.StatusCode}"
                        }
                    }
                };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Connection error when fetching clients from API");
                return new ApiResult<List<UserDto>>
                {
                    IsSuccess = false,
                    Errors = new List<ApiError>
                    {
                        new ApiError
                        {
                            Code = "CONNECTION_ERROR",
                            Description = $"Cannot connect to Postam API at {_httpClient.BaseAddress}. Please ensure the API is running. Error: {ex.Message}"
                        }
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching clients from API");
                return new ApiResult<List<UserDto>>
                {
                    IsSuccess = false,
                    Errors = new List<ApiError>
                    {
                        new ApiError
                        {
                            Code = "EXCEPTION",
                            Description = ex.Message
                        }
                    }
                };
            }
        }
    }
}
