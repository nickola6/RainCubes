using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public abstract class PlatformActivatedObject : MonoBehaviour
{
    protected Rigidbody Rigidbody { get; private set; }
    protected bool IsActivated { get; private set; }

    protected virtual void Awake()
    {
        Rigidbody = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (IsActivated)
            return;

        if (collision.gameObject.TryGetComponent(out Platform _))
        {
            IsActivated = true;
            OnActivated();
        }
    }

    public virtual void ResetState()
    {
        IsActivated = false;
        Rigidbody.velocity = Vector3.zero;
        Rigidbody.angularVelocity = Vector3.zero;
    }

    public abstract void ForceLifeEnded();
    protected abstract void OnActivated();
}