using System;
using UnityEngine;

public abstract class SpawnerStatsProvider : MonoBehaviour
{
    public event Action StatsChanged;

    public int TotalSpawnedCount { get; protected set; }
    public int TotalCreatedCount { get; protected set; }
    public abstract int ActiveCount { get; }

    protected void NotifyStatsChanged()
    {
        StatsChanged?.Invoke();
    }
}