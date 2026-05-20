using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using MiniAsrsSystem.Shared.Models;

namespace MiniAsrsSystem.Dashboard.Services;

public sealed class AsrsApiClient(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await httpClient.GetFromJsonAsync<DashboardDto>("api/dashboard", JsonOptions, cancellationToken)
                   ?? new DashboardDto();
        }
        catch
        {
            return new DashboardDto();
        }
    }

    public Task<StoreRequestResponseDto> RequestStoreAsync(StoreRequestDto request, CancellationToken cancellationToken = default)
        => PostAsync<StoreRequestDto, StoreRequestResponseDto>("api/storage/store-request", request, cancellationToken);

    public Task<ApiResponseDto> ConfirmStoreAsync(ConfirmStoreRequestDto request, CancellationToken cancellationToken = default)
        => PostAsync<ConfirmStoreRequestDto, ApiResponseDto>("api/storage/confirm-store", request, cancellationToken);

    public Task<RetrieveRequestResponseDto> RequestRetrieveAsync(RetrieveRequestDto request, CancellationToken cancellationToken = default)
        => PostAsync<RetrieveRequestDto, RetrieveRequestResponseDto>("api/storage/retrieve-request", request, cancellationToken);

    public Task<ApiResponseDto> ConfirmRetrieveAsync(ConfirmRetrieveRequestDto request, CancellationToken cancellationToken = default)
        => PostAsync<ConfirmRetrieveRequestDto, ApiResponseDto>("api/storage/confirm-retrieve", request, cancellationToken);

    private async Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest request, CancellationToken cancellationToken)
        where TResponse : ApiResponseDto, new()
    {
        try
        {
            var response = await httpClient.PostAsJsonAsync(url, request, JsonOptions, cancellationToken);
            var payload = await response.Content.ReadFromJsonAsync<TResponse>(JsonOptions, cancellationToken);

            if (payload is not null)
            {
                return payload;
            }

            return new TResponse
            {
                Success = response.IsSuccessStatusCode,
                Message = response.IsSuccessStatusCode
                    ? "Operation completed."
                    : $"Request failed with status code {(int)response.StatusCode}."
            };
        }
        catch (Exception exception)
        {
            return new TResponse
            {
                Success = false,
                Message = $"Could not reach API: {exception.Message}"
            };
        }
    }
}
