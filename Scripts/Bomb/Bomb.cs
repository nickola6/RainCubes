using UnityEngine;

[RequireComponent(typeof(BombFadeEffect))]
[RequireComponent(typeof(BombExplosion))]
public class Bomb : PlatformActivatedObject
{
    [SerializeField] private float _minFadeTime = 2f;
    [SerializeField] private float _maxFadeTime = 5f;

    private BombFadeEffect _fadeEffect;
    private BombExplosion _explosion;

    protected override void Awake()
    {
        base.Awake();

        _fadeEffect = GetComponent<BombFadeEffect>();
        _explosion = GetComponent<BombExplosion>();
    }

    public override void ResetState()
    {
        base.ResetState();

        _fadeEffect.ResetAppearance();
    }

    protected override void OnActivated()
    {
        float fadeTime = Random.Range(_minFadeTime, _maxFadeTime);
        _fadeEffect.StartFading(fadeTime, HandleFadeCompleted);
    }

    private void HandleFadeCompleted()
    {
        _explosion.Explode(transform.position);

        NotifyLifeEnded();
    }
}