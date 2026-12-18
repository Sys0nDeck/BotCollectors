using System.Collections.Generic;
using UnityEngine;

public class Scaner : MonoBehaviour
{
    [SerializeField] private ResourceSpawner _resourceSpawner;
    private List<Vector3> _scannedResourcePositions;
    private ResourceProvider _resourceProvider;

    public Vector3 GetAvaiableResourcePosition()
    {
        if (_resourceProvider == null)
            return Vector3.zero;

        return _resourceProvider.GetAvaiableResourcePosition();
    }

    public void Scan()
    {
        if (_scannedResourcePositions == null)
            _scannedResourcePositions = new List<Vector3>();

        _scannedResourcePositions = _resourceSpawner.GetResourcePositions();
        _resourceProvider = new ResourceProvider(_scannedResourcePositions);
    }
}
