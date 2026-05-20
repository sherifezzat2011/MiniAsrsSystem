using Microsoft.EntityFrameworkCore;
using MiniAsrsSystem.Api.Data;
using MiniAsrsSystem.Api.Entities;
using MiniAsrsSystem.Shared.Enums;
using MiniAsrsSystem.Shared.Models;

namespace MiniAsrsSystem.Api.Services;

public sealed class StorageService(AsrsDbContext dbContext) : IStorageService
{
    public async Task<StoreRequestResponseDto> RequestStoreAsync(StoreRequestDto request, CancellationToken cancellationToken = default)
    {
        var qrCode = NormalizeQrCode(request.ProductQrCode);
        if (string.IsNullOrWhiteSpace(qrCode))
        {
            return await FailStoreRequestAsync("QR code is required.", cancellationToken: cancellationToken);
        }

        var productName = NormalizeName(request.ProductName);

        var alreadyStored = await dbContext.StorageSlots.AnyAsync(slot =>
            slot.ProductQrCode == qrCode &&
            (slot.Status == SlotStatus.Occupied || slot.Status == SlotStatus.ReservedForStore), cancellationToken);

        if (alreadyStored)
        {
            return await FailStoreRequestAsync("Product already stored", qrCode, productName, cancellationToken);
        }

        var emptySlot = await dbContext.StorageSlots
            .Where(slot => slot.Status == SlotStatus.Empty)
            .OrderBy(slot => slot.SlotNumber)
            .FirstOrDefaultAsync(cancellationToken);

        if (emptySlot is null)
        {
            return await FailStoreRequestAsync("No empty slot available", qrCode, productName, cancellationToken);
        }

        emptySlot.Status = SlotStatus.ReservedForStore;
        emptySlot.ProductQrCode = qrCode;
        emptySlot.ProductName = productName;
        emptySlot.UpdatedAtUtc = DateTime.UtcNow;

        await AddHistoryAsync("StoreRequest", qrCode, productName, emptySlot.SlotNumber, "Pending", $"Move to slot {emptySlot.SlotNumber}", cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new StoreRequestResponseDto
        {
            Success = true,
            SlotNumber = emptySlot.SlotNumber,
            Message = $"Move to slot {emptySlot.SlotNumber}"
        };
    }

    public async Task<ApiResponseDto> ConfirmStoreAsync(ConfirmStoreRequestDto request, CancellationToken cancellationToken = default)
    {
        var qrCode = NormalizeQrCode(request.ProductQrCode);
        if (string.IsNullOrWhiteSpace(qrCode))
        {
            return await FailResponseAsync("StoreConfirmed", "QR code is required.", cancellationToken);
        }

        var slot = await dbContext.StorageSlots.FirstOrDefaultAsync(storageSlot =>
            storageSlot.SlotNumber == request.SlotNumber &&
            storageSlot.ProductQrCode == qrCode &&
            storageSlot.Status == SlotStatus.ReservedForStore, cancellationToken);

        if (slot is null)
        {
            return await FailResponseAsync("StoreConfirmed", "Store confirmation does not match a reserved slot.", qrCode, null, request.SlotNumber, cancellationToken);
        }

        slot.Status = SlotStatus.Occupied;
        slot.UpdatedAtUtc = DateTime.UtcNow;

        var product = await dbContext.Products.FirstOrDefaultAsync(existing => existing.QrCode == qrCode, cancellationToken);
        if (product is null)
        {
            await dbContext.Products.AddAsync(new Product
            {
                QrCode = qrCode,
                Name = slot.ProductName ?? qrCode,
                CreatedAtUtc = DateTime.UtcNow
            }, cancellationToken);
        }
        else if (!string.IsNullOrWhiteSpace(slot.ProductName))
        {
            product.Name = slot.ProductName!;
        }

        await AddHistoryAsync("StoreConfirmed", qrCode, slot.ProductName, slot.SlotNumber, "Success", "Product stored successfully", cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new ApiResponseDto
        {
            Success = true,
            Message = "Product stored successfully"
        };
    }

    public async Task<RetrieveRequestResponseDto> RequestRetrieveAsync(RetrieveRequestDto request, CancellationToken cancellationToken = default)
    {
        var qrCode = NormalizeQrCode(request.ProductQrCode);
        if (string.IsNullOrWhiteSpace(qrCode))
        {
            return await FailRetrieveRequestAsync("QR code is required.", cancellationToken: cancellationToken);
        }

        var slot = await dbContext.StorageSlots
            .OrderBy(storageSlot => storageSlot.SlotNumber)
            .FirstOrDefaultAsync(storageSlot =>
                storageSlot.ProductQrCode == qrCode &&
                storageSlot.Status == SlotStatus.Occupied, cancellationToken);

        if (slot is null)
        {
            return await FailRetrieveRequestAsync("Product not found", qrCode, cancellationToken);
        }

        slot.Status = SlotStatus.ReservedForRetrieve;
        slot.UpdatedAtUtc = DateTime.UtcNow;

        await AddHistoryAsync("RetrieveRequest", qrCode, slot.ProductName, slot.SlotNumber, "Pending", $"Product found in slot {slot.SlotNumber}", cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new RetrieveRequestResponseDto
        {
            Success = true,
            SlotNumber = slot.SlotNumber,
            Message = $"Product found in slot {slot.SlotNumber}"
        };
    }

    public async Task<ApiResponseDto> ConfirmRetrieveAsync(ConfirmRetrieveRequestDto request, CancellationToken cancellationToken = default)
    {
        var qrCode = NormalizeQrCode(request.ProductQrCode);
        if (string.IsNullOrWhiteSpace(qrCode))
        {
            return await FailResponseAsync("RetrieveConfirmed", "QR code is required.", cancellationToken);
        }

        var slot = await dbContext.StorageSlots.FirstOrDefaultAsync(storageSlot =>
            storageSlot.SlotNumber == request.SlotNumber &&
            storageSlot.ProductQrCode == qrCode &&
            storageSlot.Status == SlotStatus.ReservedForRetrieve, cancellationToken);

        if (slot is null)
        {
            return await FailResponseAsync("RetrieveConfirmed", "Retrieve confirmation does not match a reserved slot.", qrCode, null, request.SlotNumber, cancellationToken);
        }

        var productName = slot.ProductName;
        slot.Status = SlotStatus.Empty;
        slot.ProductQrCode = null;
        slot.ProductName = null;
        slot.UpdatedAtUtc = DateTime.UtcNow;

        await AddHistoryAsync("RetrieveConfirmed", qrCode, productName, request.SlotNumber, "Success", "Product retrieved successfully", cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new ApiResponseDto
        {
            Success = true,
            Message = "Product retrieved successfully"
        };
    }

    public async Task<IReadOnlyList<StorageSlotDto>> GetSlotsAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.StorageSlots
            .OrderBy(slot => slot.SlotNumber)
            .Select(slot => new StorageSlotDto
            {
                Id = slot.Id,
                SlotNumber = slot.SlotNumber,
                Status = slot.Status,
                ProductQrCode = slot.ProductQrCode,
                ProductName = slot.ProductName,
                UpdatedAtUtc = slot.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ProductDto>> GetStoredProductsAsync(CancellationToken cancellationToken = default)
    {
        var storedSlots = await dbContext.StorageSlots
            .Where(slot => slot.Status == SlotStatus.Occupied && slot.ProductQrCode != null)
            .OrderBy(slot => slot.SlotNumber)
            .ToListAsync(cancellationToken);

        var productLookup = await dbContext.Products
            .Where(product => storedSlots.Select(slot => slot.ProductQrCode!).Contains(product.QrCode))
            .ToDictionaryAsync(product => product.QrCode, cancellationToken);

        return storedSlots.Select(slot =>
        {
            productLookup.TryGetValue(slot.ProductQrCode!, out var product);
            return new ProductDto
            {
                Id = product?.Id ?? 0,
                QrCode = slot.ProductQrCode!,
                Name = slot.ProductName ?? product?.Name ?? string.Empty,
                SlotNumber = slot.SlotNumber,
                CreatedAtUtc = product?.CreatedAtUtc ?? slot.UpdatedAtUtc
            };
        }).ToList();
    }

    public async Task<IReadOnlyList<OperationHistoryDto>> GetHistoryAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.OperationHistories
            .OrderByDescending(history => history.CreatedAtUtc)
            .Take(50)
            .Select(history => new OperationHistoryDto
            {
                Id = history.Id,
                Action = history.Action,
                ProductQrCode = history.ProductQrCode,
                ProductName = history.ProductName,
                SlotNumber = history.SlotNumber,
                Status = history.Status,
                Message = history.Message,
                CreatedAtUtc = history.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var slots = await GetSlotsAsync(cancellationToken);
        var products = await GetStoredProductsAsync(cancellationToken);
        var history = await GetHistoryAsync(cancellationToken);

        return new DashboardDto
        {
            TotalSlots = slots.Count,
            EmptySlots = slots.Count(slot => slot.Status == SlotStatus.Empty),
            OccupiedSlots = slots.Count(slot => slot.Status == SlotStatus.Occupied),
            ReservedSlots = slots.Count(slot => slot.Status is SlotStatus.ReservedForStore or SlotStatus.ReservedForRetrieve),
            CurrentSlots = slots.ToList(),
            StoredProducts = products.ToList(),
            LatestHistory = history.ToList()
        };
    }

    private async Task<StoreRequestResponseDto> FailStoreRequestAsync(
        string message,
        string qrCode = "",
        string? productName = null,
        CancellationToken cancellationToken = default)
    {
        await AddHistoryAsync("StoreRequest", qrCode, productName, null, "Failed", message, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new StoreRequestResponseDto
        {
            Success = false,
            Message = message
        };
    }

    private async Task<RetrieveRequestResponseDto> FailRetrieveRequestAsync(
        string message,
        string qrCode = "",
        CancellationToken cancellationToken = default)
    {
        await AddHistoryAsync("RetrieveRequest", qrCode, null, null, "Failed", message, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new RetrieveRequestResponseDto
        {
            Success = false,
            Message = message
        };
    }

    private async Task<ApiResponseDto> FailResponseAsync(
        string action,
        string message,
        CancellationToken cancellationToken = default)
    {
        return await FailResponseAsync(action, message, string.Empty, null, null, cancellationToken);
    }

    private async Task<ApiResponseDto> FailResponseAsync(
        string action,
        string message,
        string qrCode,
        string? productName,
        int? slotNumber,
        CancellationToken cancellationToken = default)
    {
        await AddHistoryAsync(action, qrCode, productName, slotNumber, "Failed", message, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new ApiResponseDto
        {
            Success = false,
            Message = message
        };
    }

    private async Task AddHistoryAsync(
        string action,
        string qrCode,
        string? productName,
        int? slotNumber,
        string status,
        string message,
        CancellationToken cancellationToken)
    {
        await dbContext.OperationHistories.AddAsync(new OperationHistory
        {
            Action = action,
            ProductQrCode = qrCode,
            ProductName = productName,
            SlotNumber = slotNumber,
            Status = status,
            Message = message,
            CreatedAtUtc = DateTime.UtcNow
        }, cancellationToken);
    }

    private static string NormalizeQrCode(string? qrCode) => qrCode?.Trim() ?? string.Empty;

    private static string? NormalizeName(string? productName) => string.IsNullOrWhiteSpace(productName) ? null : productName.Trim();
}
