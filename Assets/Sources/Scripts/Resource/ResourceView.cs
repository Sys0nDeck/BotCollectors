using System;
using UnityEngine;

public class ResourceView : MonoBehaviour
{
    public event Action<ResourceView> ResourceHided;

    public Resource Data { get; private set; }

    public void Initialize(Resource stack)
    {
        Data = stack;
    }

    public void Hide()
    {
        ResourceHided?.Invoke(this);
        Destroy(gameObject);
    }
}
