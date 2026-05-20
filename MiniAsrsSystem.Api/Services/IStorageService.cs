using MiniAsrsSystem.Shared.Models;

namespace MiniAsrsSystem.Api.Services;

public interface IStorageService
{
    Task<StoreRequestResponseDto> RequestStoreAsync(StoreRequestDto request, CancellationToken cancellationToken = default);
    Task<ApiResponseDto> ConfirmStoreAsync(ConfirmStoreRequestDto request, CancellationToken cancellationToken = default);
    Task<RetrieveRequestResponseDto> RequestRetrieveAsync(RetrieveRequestDto request, CancellationToken cancellationToken = default);
    Task<ApiResponseDto> ConfirmRetrieveAsync(ConfirmRetrieveRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StorageSlotDto>> GetSlotsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductDto>> GetStoredProductsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OperationHistoryDto>> GetHistoryAsync(CancellationToken cancellationToken = default);
    Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
}
