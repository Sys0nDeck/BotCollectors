using System.Collections.Generic;
using UnityEngine;

public class ResourceProvider
{
    private Queue<Vector3> _avaiableResource;

    public ResourceProvider(IEnumerable<Vector3> resourcePositions)
    {
        _avaiableResource = new Queue<Vector3>(resourcePositions);
    }

    public Vector3 GetAvaiableResourcePosition()
    {
        if (_avaiableResource == null)
            return Vector3.zero;

        if (_avaiableResource.TryDequeue(out var resource))
            return resource;

        return Vector3.zero;
    }
}
