using System.Collections.Generic;
using System.Linq;

public class ResourceProvider
{
    private List<ResourceView> _avaiableResource;
    private List<ResourceView> _bisyResources;

    public ResourceProvider()
    {
        _avaiableResource = new List<ResourceView>();
        _bisyResources = new List<ResourceView>();
    }

    public void AddNewResources(IEnumerable<ResourceView> newResources)
    {
        _avaiableResource = _avaiableResource.Union(newResources).Except(_bisyResources).ToList();
    }

    public ResourceView GetAvaiableResourcePosition()
    {
        if (_avaiableResource == null)
            return null;

        foreach(var resource in _avaiableResource)
        {
            _bisyResources.Add(resource);
            _avaiableResource.Remove(resource);
            resource.ResourceHided += RemoveFromList;
            return resource;
        }

        return null;
    }

    private void RemoveFromList(ResourceView resource)
    {
        resource.ResourceHided -= RemoveFromList;
        _bisyResources?.Remove(resource);
    }
}
