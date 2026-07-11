using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
[RequireComponent(typeof(CubeColorEffect))]
public class Cube : PlatformActivatedObject
{
    private const float MinActiveLifetime = 2f;
    private const float MaxActiveLifetime = 5f;

    private CubeColorEffect _colorEffect;

    protected override void Awake()
    {
        base.Awake();

        _colorEffect = GetComponent<CubeColorEffect>();
    }

    public override void ResetState()
    {
        base.ResetState();

        _colorEffect.ResetColor();
    }

    protected override void OnActivated()
    {
        _colorEffect.ApplyRandomColor();
        float lifetime = Random.Range(MinActiveLifetime, MaxActiveLifetime);

        StartCoroutine(LifeRoutine(lifetime));
    }

    private IEnumerator LifeRoutine(float delay)
    {
        WaitForSeconds wait = new WaitForSeconds(delay);

        yield return wait;

        NotifyLifeEnded();
    }
}