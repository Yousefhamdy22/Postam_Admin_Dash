using Admin_Dash.Models;
using Admin_Dash.Services.Abstraction;
using Application.Features.Packages.Common.Dto;
using Domian.Entities.Packages;
using Application.Features.Packages.Command.RecivePackages;
using System.Net.Http.Json;

namespace Admin_Dash.Services.Implementtation
{
    public class PackageService : IPackageService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PackageService> _logger;

        public PackageService(HttpClient httpClient, ILogger<PackageService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public Task<bool> DeletePackageAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<ApiResult<IEnumerable<PackageDto>>> GetPacakges()
        {
           _logger.LogInformation("Fetching packages from API at {BaseUrl}", _httpClient.BaseAddress);
            var response = _httpClient.GetAsync("/api/Packages").Result;
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadFromJsonAsync<ApiResult<IEnumerable<PackageDto>>>().Result;
                if (result != null)
                {
                    _logger.LogInformation("Successfully fetched packages");
                    return Task.FromResult(result);
                }
            }
            _logger.LogWarning("Failed to fetch packages. Status: {Status}", response.StatusCode);
            return Task.FromResult(new ApiResult<IEnumerable<PackageDto>>
            {
                IsSuccess = false,
                Errors = new List<ApiError>
                {
                    new ApiError
                    {
                        Code = "API_ERROR",
                        Description = $"Failed to fetch packages. Status: {response.StatusCode}"
                    }
                }
            });
        }

        public Task<ApiResult<PackageDto>> GetPAcakgeWithTrackingNumber(string trackingNumber)
        {
            _logger.LogInformation("Fetching package with tracking number {TrackingNumber} from API at {BaseUrl}"
                , trackingNumber, _httpClient.BaseAddress);

            var response = _httpClient.GetAsync($"/api/Package/track/{{trackingNumber}}").Result;
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadFromJsonAsync<ApiResult<PackageDto>>().Result;
                if (result != null)
                {
                    _logger.LogInformation("Successfully fetched package with tracking number {TrackingNumber}", trackingNumber);
                    return Task.FromResult(result);
                }

            }

            _logger.LogWarning("Failed to fetch package with tracking number {TrackingNumber}. Status: {Status}"
                , trackingNumber, response.StatusCode);

            return Task.FromResult(new ApiResult<PackageDto>
            {
                 IsSuccess = false,
                 Errors = new List<ApiError>
                 {
                     new ApiError
                     {
                         Code = "API_ERROR",
                         Description = $"Failed to fetch package with tracking number " +
                         $"{trackingNumber}. Status: {response.StatusCode}"
                     }
                 }
            });
        }

        public Task<Dictionary<PackageStatus, int>> GetStatusCountsAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResult<PackageDto>> ReceivePackageAsync(ReceivePackageCommand command)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync("/api/Packages/receive", command);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ApiResult<PackageDto>>();
                    if (result != null) return result;
                }

                _logger.LogWarning("ReceivePackageAsync failed. Status: {Status}", response.StatusCode);
                return new ApiResult<PackageDto>
                {
                    IsSuccess = false,
                    Errors = new List<ApiError> { new ApiError { Code = "API_ERROR", Description = $"Receive failed: {response.StatusCode}" } }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ReceivePackageAsync");
                return new ApiResult<PackageDto>
                {
                    IsSuccess = false,
                    Errors = new List<ApiError> { new ApiError { Code = "EXCEPTION", Description = ex.Message } }
                };
            }
        }
    }
}
