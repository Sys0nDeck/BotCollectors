using System;
using System.Collections.Generic;
using UnityEngine;

public class ResourceSpawner : MonoBehaviour
{
    [SerializeField] private ResourceFactory _resourceFactory;
    [SerializeField] private float _minScanRadius = 10f;
    [SerializeField] private float _maxScanRadius = 40f;
    [SerializeField] private int _minSpawnResource = 5;
    [SerializeField] private int _maxSpawnResource = 10;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _minScanRadius);
        Gizmos.DrawWireSphere(transform.position, _maxScanRadius);
    }

    public List<Vector3> GetResourcePositions()
    {
        var resources = SpawnResource();
        var resourcePositions = new List<Vector3>();

        foreach (var resource in resources)
            resourcePositions.Add(resource.transform.position);

        return resourcePositions;
    }

    private List<Resource> SpawnResource()
    {
        var spawnedResources = new List<Resource>();

        int resourceCount = UnityEngine.Random.Range(_minSpawnResource, _maxSpawnResource + 1);
        var points = GetRandomPoints(resourceCount, _minScanRadius, _maxScanRadius);

        foreach (var point in points)
        {
            ResourceType resourceType = GetRandomResourceType();
            ResourceStack stack = new ResourceStack(resourceType, 1);
            var resource = _resourceFactory.SpawnResource(stack);
            resource.transform.PlaceOnSurface(point);
            spawnedResources.Add(resource);
        }

        return spawnedResources;
    }

    private List<Vector3> GetRandomPoints(int pointCount, float minRadius, float maxRadius)
    {
        var points = new List<Vector3>();

        for (int i = 0; i < pointCount; i++)
        {
            Vector2 randomCircle = UnityEngine.Random.insideUnitCircle;
            float randomDistance = UnityEngine.Random.Range(minRadius, maxRadius);
            Vector2 offset = randomCircle.normalized * randomDistance;

            Vector3 point = transform.position + new Vector3(offset.x, 0f, offset.y);
            points.Add(point);
        }

        return points;
    }

    private ResourceType GetRandomResourceType()
    {
        var resourceTypes = Enum.GetValues(typeof(ResourceType)) as ResourceType[];
        int randomIndex = UnityEngine.Random.Range(0, resourceTypes.Length);

        return resourceTypes[randomIndex];
    }
}
