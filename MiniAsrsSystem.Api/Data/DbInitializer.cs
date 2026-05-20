using Microsoft.EntityFrameworkCore;
using MiniAsrsSystem.Api.Entities;
using MiniAsrsSystem.Shared.Enums;

namespace MiniAsrsSystem.Api.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AsrsDbContext>();

        await dbContext.Database.EnsureCreatedAsync();

        if (await dbContext.StorageSlots.AnyAsync())
        {
            return;
        }

        var now = DateTime.UtcNow;
        var slots = Enumerable.Range(1, 4)
            .Select(slotNumber => new StorageSlot
            {
                SlotNumber = slotNumber,
                Status = SlotStatus.Empty,
                UpdatedAtUtc = now
            });

        await dbContext.StorageSlots.AddRangeAsync(slots);
        await dbContext.SaveChangesAsync();
    }
}
