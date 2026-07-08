using UnityEngine;

public class Converter : MonoBehaviour
{
    [SerializeField] private CubeSpawner _cubeSpawner;
    [SerializeField] private BombSpawner _bombSpawner;

    private void OnEnable()
    {
        _cubeSpawner.CubeDestroyed += HandleCubeDestroyed;
    }

    private void OnDisable()
    {
        _cubeSpawner.CubeDestroyed -= HandleCubeDestroyed;
    }

    private void HandleCubeDestroyed(Vector3 position)
    {
        _bombSpawner.SpawnAt(position);
    }
}