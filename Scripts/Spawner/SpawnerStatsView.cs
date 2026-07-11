using TMPro;
using UnityEngine;

public class SpawnerStatsView : MonoBehaviour
{
    [SerializeField] private SpawnerStatsProvider _spawner;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private SpawnerTitle _title;

    private void OnEnable()
    {
        _spawner.StatsChanged += UpdateView;

        UpdateView();
    }

    private void OnDisable()
    {
        _spawner.StatsChanged -= UpdateView;
    }

    private void UpdateView()
    {
        _text.text = $"{_title}\n" +
            $"Spawned: {_spawner.TotalSpawnedCount}\n" +
            $"Created: {_spawner.TotalCreatedCount}\n" +
            $"Active: {_spawner.ActiveCount}";
    }
}