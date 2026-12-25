using UnityEngine;

public class Backpack : MonoBehaviour
{
    [SerializeField] private Transform _resourcePosition;

    private ResourceView _resource;

    public bool IsEmpty
        => _resource == null || _resource.Data.Quantity == 0;

    public void Pack(ResourceView resource)
    {
        if (_resource != null)
            return;

        resource.transform.SetParent(_resourcePosition);
        resource.transform.localPosition = Vector3.zero;
        resource.transform.right = _resourcePosition.forward;
        _resource = resource;
    }

    public ResourceView Unpack()
    {
        _resourcePosition.transform.DetachChildren();
        return _resource;
    }
}
