using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class CubeColorEffect : MonoBehaviour
{
    private Renderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
    }

    public void ResetColor()
    {
        _renderer.material.color = Color.white;
    }

    public void ApplyRandomColor()
    {
        _renderer.material.color = Random.ColorHSV();
    }
}