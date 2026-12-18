using System;
using System.Collections.Generic;

public class Warehouse
{
    private List<ResourceStack> _resources;

    public event Action<ResourceStack> ResourceValueChanged;

    public Warehouse()
    {
        _resources = new List<ResourceStack>();
    }

    public List<ResourceStack> Resources
        => new List<ResourceStack>(_resources);

    public void Add(ResourceStack stack)
    {
        var warehouseStack = GetStack(stack.Type);
        warehouseStack.Add(stack.Quantity);
        SendNotify(warehouseStack);
    }

    private ResourceStack GetStack(ResourceType resourceType)
    {
        foreach (ResourceStack stack in _resources)
        {
            if (resourceType == stack.Type)
                return stack;
        }

        var newStack = new ResourceStack(resourceType, 0);
        _resources.Add(newStack);

        return newStack;
    }

    private void SendNotify(ResourceStack stack)
    {
        ResourceValueChanged?.Invoke(stack);
    }
}
