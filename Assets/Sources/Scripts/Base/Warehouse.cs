using System;
using System.Collections.Generic;

public class Warehouse
{
    private List<Resource> _resources;

    public event Action<Resource> ResourceValueChanged;

    public Warehouse()
    {
        _resources = new List<Resource>();
    }

    public List<Resource> Resources
        => new List<Resource>(_resources);

    public void Add(Resource stack)
    {
        var warehouseStack = GetStack(stack.Type);
        warehouseStack.Add(stack.Quantity);
        SendNotify(warehouseStack);
    }

    private Resource GetStack(ResourceType resourceType)
    {
        foreach (Resource stack in _resources)
        {
            if (resourceType == stack.Type)
                return stack;
        }

        var newStack = new Resource(resourceType, 0);
        _resources.Add(newStack);

        return newStack;
    }

    private void SendNotify(Resource stack)
    {
        ResourceValueChanged?.Invoke(stack);
    }
}
