using UnityEngine;

public class BombSpawner : Spawner<Bomb>
{
    public void SpawnAt(Vector3 position)
    {
        Bomb bomb = Spawn();
        bomb.transform.position = position;
    }

    protected override void OnGet(Bomb bomb)
    {
        bomb.ResetState();
        bomb.LifeEnded += HandleLifeEnded;
    }

    protected override void OnRelease(Bomb bomb)
    {
        bomb.LifeEnded -= HandleLifeEnded;
    }

    private void HandleLifeEnded(PlatformActivatedObject platformActivatedObject)
    {
        Release((Bomb)platformActivatedObject);
    }
}