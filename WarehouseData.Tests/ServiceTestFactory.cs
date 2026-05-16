using WarehouseData.Seed;
using WarehouseData.Services;

namespace WarehouseData.Tests;

internal static class ServiceTestFactory
{
    public static DataStore CreateStore()
    {
        var store = new DataStore();
        SeedDataService.Fill(store);
        return store;
    }
}
