using System;
using UnityEngine;

public class Resource : MonoBehaviour
{
    public event Action<Resource> ResourceHided;

    public ResourceStack Data { get; private set; }

    public void Initialize(ResourceStack stack)
    {
        Data = stack;
    }

    public void Hide()
    {
        ResourceHided?.Invoke(this);
        Destroy(gameObject);
    }
}
