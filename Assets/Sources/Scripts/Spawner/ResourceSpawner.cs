using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceSpawner : MonoBehaviour
{
    [SerializeField] private ResourceFactory _resourceFactory;
    [SerializeField] private float _spawnCooldown = 10f;
    [SerializeField] private float _minSpawnRadius = 10f;
    [SerializeField] private float _maxSpawnRadius = 40f;
    [SerializeField] private int _minSpawnResource = 3;
    [SerializeField] private int _maxSpawnResource = 7;
    [SerializeField] private int _maxSpawnCount = 30;

    private List<ResourceView> _spawnedResources;
    private Coroutine _spawnCoroutine;

    private void Awake()
    {
        _spawnedResources = new List<ResourceView>();
    }

    private void OnEnable()
    {
        _spawnCoroutine = StartCoroutine(StartSpawnResource());
    }

    private void OnDisable()
    {
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = null;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _minSpawnRadius);
        Gizmos.DrawWireSphere(transform.position, _maxSpawnRadius);
    }

    private void SpawnResource()
    {
        int resourceCount = UnityEngine.Random.Range(_minSpawnResource, _maxSpawnResource + 1);
        var points = GetRandomPoints(resourceCount, _minSpawnRadius, _maxSpawnRadius);

        foreach (var point in points)
        {
            ResourceType resourceType = GetRandomResourceType();
            Resource stack = new Resource(resourceType, 1);
            var resource = _resourceFactory.SpawnResource(stack);
            resource.transform.PlaceOnSurface(point);
            _spawnedResources.Add(resource);
            resource.ResourceHided += RemoveFromList;
        }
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

    private void RemoveFromList(ResourceView resource)
    {
        _spawnedResources.Remove(resource);
    }

    private IEnumerator StartSpawnResource()
    {
        var spawnCooldown = new WaitForSeconds(_spawnCooldown);
        bool isSpawning = true;

        while (isSpawning)
        {
            if (_spawnedResources.Count < _maxSpawnCount)
                SpawnResource();

            yield return spawnCooldown;
        }
    }
}
