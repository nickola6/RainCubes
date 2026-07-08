using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Renderer))]
public class Cube : MonoBehaviour
{
    private const float MinActiveLifeTime = 2f;
    private const float MaxActiveLifeTime = 5f;

    [SerializeField] private float _fallTimeout = 10f;

    protected Rigidbody _rigidbody;
    protected Renderer _renderer;
    protected bool _isActive;

    private Coroutine _fallTimeoutCoroutine;

    public event Action<Cube> LifeEnded;

    protected virtual void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _renderer = GetComponent<Renderer>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_isActive)
            return;

        if (collision.gameObject.TryGetComponent(out Platform _))
            Activate();
    }

    public virtual void ResetState(Color baseColor)
    {
        _isActive = false;
        _renderer.material.color = baseColor;
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;

        StopFallTimeoutRoutine();

        _fallTimeoutCoroutine = StartCoroutine(FallTimeoutRoutine());
    }

    protected virtual void Activate()
    {
        _isActive = true;
        _renderer.material.color = UnityEngine.Random.ColorHSV();

        StopFallTimeoutRoutine();

        float lifeTime = UnityEngine.Random.Range(MinActiveLifeTime, MaxActiveLifeTime);

        StartCoroutine(LiveRoutine(lifeTime));
    }

    protected void NotifyLifeEnded()
    {
        LifeEnded?.Invoke(this);
    }

    private IEnumerator LiveRoutine(float delay)
    {
        WaitForSeconds wait = new WaitForSeconds(delay);

        while (isActiveAndEnabled)
        {
            yield return wait;

            NotifyLifeEnded();
        }
    }

    private IEnumerator FallTimeoutRoutine()
    {
        yield return new WaitForSeconds(_fallTimeout);

        if (_isActive == false)
            NotifyLifeEnded();

        _fallTimeoutCoroutine = null;
    }

    private void StopFallTimeoutRoutine()
    {
        if (_fallTimeoutCoroutine != null)
        {
            StopCoroutine(_fallTimeoutCoroutine);

            _fallTimeoutCoroutine = null;
        }
    }
}