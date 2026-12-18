using UnityEngine;

public class ResourceFactory : MonoBehaviour
{
    [SerializeField] private ResourceRegistry _registry;

    public Resource SpawnResource(ResourceStack stack)
    {
        Resource prefab = _registry.GetResourcePrefab(stack.Type);

        if (prefab == null)
            return null;

        Resource instance = Instantiate(prefab);
        instance.Initialize(stack);

        return instance;
    }
}
