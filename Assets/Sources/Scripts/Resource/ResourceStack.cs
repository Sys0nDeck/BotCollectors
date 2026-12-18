public class ResourceStack
{
    private ResourceType _resourceType;
    private int _quantity;

    public ResourceType Type => _resourceType;
    public int Quantity => _quantity;

    public ResourceStack (ResourceType resourceType, int quantity)
    {
        _resourceType = resourceType;
        _quantity = quantity;
    }

    public void Add(int amount)
    {
        _quantity += amount;
    }

    public int Give(int amount)
    {
        if (IsEnought(amount))
        {
            _quantity -= amount;
            return amount;
        }
        else
        {
            return 0;
        }
    }

    private bool IsEnought(int amount)
        => amount <= _quantity;
}
