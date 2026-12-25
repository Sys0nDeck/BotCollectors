using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ResourceRegistry", menuName = "Resource/Resource Registry", order = 51)]
public class ResourceRegistry : ScriptableObject
{
    [Serializable]
    public class ResourceEntry
    {
        public ResourceType Type;
        public ResourceView ResourcePrefab;
    }

    [SerializeField] private List<ResourceEntry> _resources;

    public ResourceView GetResourcePrefab(ResourceType type)
    {
        return GetPrefab(type).ResourcePrefab;
    }

    private ResourceEntry GetPrefab(ResourceType type)
    {
        var entry = _resources.Find(r => r.Type == type);

        if (entry == null)
        {
            Debug.Log($"Prefab {type} not found");
            return null;
        }

        return entry;
    }
}
