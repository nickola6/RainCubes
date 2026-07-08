using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Renderer))]
public class Bomb : Cube
{
    private const string ModeProperty = "_Mode";
    private const string SrcBlendProperty = "_SrcBlend";
    private const string DstBlendProperty = "_DstBlend";
    private const string ZWriteProperty = "_ZWrite";
    private const string AlphaTestKeyword = "_ALPHATEST_ON";
    private const string AlphaBlendKeyword = "_ALPHABLEND_ON";
    private const string AlphaPremultiplyKeyword = "_ALPHAPREMULTIPLY_ON";

    private const float OpaqueMode = 0f;
    private const float FadeMode = 2f;
    private const int OpaqueRenderQueue = 2000;
    private const int TransparentRenderQueue = 3000;

    private const float MinAlpha = 0f;
    private const float MaxAlpha = 1f;

    [SerializeField] private float _minFadeTime = 2f;
    [SerializeField] private float _maxFadeTime = 5f;
    [SerializeField] private float _explosionRadius = 15f;
    [SerializeField] private float _explosionForce = 30f;
    [SerializeField] private float _explosionUpwardsModifier = 1f;

    private Material _material;
    private Coroutine _coroutine;

    protected override void Awake()
    {
        base.Awake();
        _material = _renderer.material;
    }

    public override void ResetState(Color baseColor)
    {
        base.ResetState(baseColor);

        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }

        SetOpaqueMode();
    }

    protected override void Activate()
    {
        _isActive = true;
        SetOpaqueMode();

        float fadeTime = Random.Range(_minFadeTime, _maxFadeTime + 1);
        _coroutine = StartCoroutine(FadeRoutine(fadeTime));
    }

    private IEnumerator FadeRoutine(float duration)
    {
        SetTransparentMode();

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            SetAlpha(Mathf.Lerp(MaxAlpha, MinAlpha, elapsedTime / duration));

            yield return null;
        }

        SetAlpha(MinAlpha);
        Explode();

        _coroutine = null;

        NotifyLifeEnded();
    }

    private void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, _explosionRadius);

        foreach (Collider collider in colliders)
        {
            if (collider.gameObject == gameObject)
                continue;

            if (collider.TryGetComponent(out Rigidbody rigidbody))
                rigidbody.AddExplosionForce(_explosionForce, transform.position, _explosionRadius, _explosionUpwardsModifier, ForceMode.Impulse);
        }
    }

    private void SetAlpha(float alpha)
    {
        Color color = _material.color;
        color.a = alpha;
        _material.color = color;
    }

    private void SetTransparentMode()
    {
        _material.SetFloat(ModeProperty, FadeMode);
        _material.SetInt(SrcBlendProperty, (int)BlendMode.SrcAlpha);
        _material.SetInt(DstBlendProperty, (int)BlendMode.OneMinusSrcAlpha);
        _material.SetInt(ZWriteProperty, 0);
        _material.DisableKeyword(AlphaTestKeyword);
        _material.EnableKeyword(AlphaBlendKeyword);
        _material.DisableKeyword(AlphaPremultiplyKeyword);
        _material.renderQueue = TransparentRenderQueue;
    }

    private void SetOpaqueMode()
    {
        _material.SetFloat(ModeProperty, OpaqueMode);
        _material.SetInt(SrcBlendProperty, (int)BlendMode.One);
        _material.SetInt(DstBlendProperty, (int)BlendMode.Zero);
        _material.SetInt(ZWriteProperty, 1);
        _material.DisableKeyword(AlphaTestKeyword);
        _material.DisableKeyword(AlphaBlendKeyword);
        _material.DisableKeyword(AlphaPremultiplyKeyword);
        _material.renderQueue = OpaqueRenderQueue;
    }
}