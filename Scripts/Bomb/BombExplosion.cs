using UnityEngine;

public class BombExplosion : MonoBehaviour
{
    [SerializeField] private float _explosionRadius = 15f;
    [SerializeField] private float _explosionForce = 30f;
    [SerializeField] private float _explosionUpwardsModifier = 1f;

    public void Explode(Vector3 origin)
    {
        Collider[] colliders = Physics.OverlapSphere(origin, _explosionRadius);

        foreach (Collider collider in colliders)
        {
            if (collider.gameObject == gameObject)
                continue;

            if (collider.TryGetComponent(out Rigidbody rigidbody))
                rigidbody.AddExplosionForce(_explosionForce, origin, _explosionRadius, _explosionUpwardsModifier, ForceMode.Impulse);
        }
    }
}