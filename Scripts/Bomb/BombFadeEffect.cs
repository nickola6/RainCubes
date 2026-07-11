using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Renderer))]
public class BombFadeEffect : MonoBehaviour
{
    private const string ModeProperty = "_Mode";
    private const string SrcBlendProperty = "_SrcBlend";
    private const string DstBlendProperty = "_DstBlend";
    private const string ZWriteProperty = "_ZWrite";
    private const string AlphaBlendKeyword = "_ALPHABLEND_ON";

    private const float OpaqueMode = 0f;
    private const float FadeMode = 2f;
    private const int OpaqueRenderQueue = 2000;
    private const int TransparentRenderQueue = 3000;

    private const float MinAlpha = 0f;
    private const float MaxAlpha = 1f;

    private Renderer _renderer;
    private Material _material;
    private Coroutine _fadeCoroutine;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _material = _renderer.material;
    }

    public void ResetAppearance()
    {
        StopFading();
        SetOpaqueMode();
        SetAlpha(MaxAlpha);
    }

    public void StartFading(float duration, Action onCompleted)
    {
        StopFading();

        _fadeCoroutine = StartCoroutine(FadeRoutine(duration, onCompleted));
    }

    private void StopFading()
    {
        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);

            _fadeCoroutine = null;
        }
    }

    private IEnumerator FadeRoutine(float duration, Action onCompleted)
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

        _fadeCoroutine = null;
        onCompleted?.Invoke();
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
        _material.EnableKeyword(AlphaBlendKeyword);
        _material.renderQueue = TransparentRenderQueue;
    }

    private void SetOpaqueMode()
    {
        _material.SetFloat(ModeProperty, OpaqueMode);
        _material.SetInt(SrcBlendProperty, (int)BlendMode.One);
        _material.SetInt(DstBlendProperty, (int)BlendMode.Zero);
        _material.SetInt(ZWriteProperty, 1);
        _material.DisableKeyword(AlphaBlendKeyword);
        _material.renderQueue = OpaqueRenderQueue;
    }
}