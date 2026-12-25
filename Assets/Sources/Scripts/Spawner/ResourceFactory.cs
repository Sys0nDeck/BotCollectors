using UnityEngine;

public class ResourceFactory : MonoBehaviour
{
    [SerializeField] private ResourceRegistry _registry;

    public ResourceView SpawnResource(Resource stack)
    {
        ResourceView prefab = _registry.GetResourcePrefab(stack.Type);

        if (prefab == null)
            return null;

        ResourceView instance = Instantiate(prefab);
        instance.Initialize(stack);

        return instance;
    }
}
