using System;
using Microsoft.Extensions.Diagnostics.ResourceMonitoring;

namespace FoodDelivery.Services.Orders.Api;

/// <summary>
/// Minimal mock implementation of ISnapshotProvider required by .NET 10 Resource Monitoring.
/// </summary>
public class MockSnapshotProvider : ISnapshotProvider
{
    public SystemResources Resources => new SystemResources();

    public Snapshot GetSnapshot() => new Snapshot();
}