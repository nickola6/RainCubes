using System;
using System.Collections;
using UnityEngine;

public class CubeSpawner : Spawner<Cube>
{
    [SerializeField] private Terrain _mainPlatform;
    [SerializeField] private float _spawnHeight = 10f;
    [SerializeField] private float _repeatRate = 0.5f;

    public event Action<Vector3> CubeDestroyed;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    protected override void OnGet(Cube cube)
    {
        cube.ResetState();
        cube.LifeEnded += HandleLifeEnded;
    }

    protected override void OnRelease(Cube cube)
    {
        cube.LifeEnded -= HandleLifeEnded;
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(_repeatRate);

        while (isActiveAndEnabled)
        {
            yield return wait;

            Cube cube = Spawn();
            cube.transform.position = GetRandomPosition();
        }
    }

    private void HandleLifeEnded(PlatformActivatedObject platformActivatedObject)
    {
        var cube = (Cube)platformActivatedObject;
        CubeDestroyed?.Invoke(cube.transform.position);

        Release(cube);
    }

    private Vector3 GetRandomPosition()
    {
        const float MinPossiblePosition = 0f;

        Vector3 position = _mainPlatform.transform.position;
        Vector3 size = _mainPlatform.terrainData.size;

        float positionX = position.x + UnityEngine.Random.Range(MinPossiblePosition, size.x);
        float positionY = position.y + _spawnHeight;
        float positionZ = position.z + UnityEngine.Random.Range(MinPossiblePosition, size.z);

        return new Vector3(positionX, positionY, positionZ);
    }
}