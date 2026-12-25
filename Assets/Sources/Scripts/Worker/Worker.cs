using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

public class Worker : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private Backpack _backpack;

    private ResourceView _targetResource;
    private Transform _baseLocation;
    private float _interactRadius = 3f;
    private Coroutine _workCoroutine;
    private bool _isBisy;

    public event Action<Worker> WorkEnded;

    public bool IsBisy => _isBisy;

    private void OnEnable()
    {
        if (_baseLocation == null)
            return;

        transform.position = _baseLocation.position;
        _isBisy = false;
    }

    private void OnDisable()
    {
        if (_workCoroutine != null)
        {
            StopCoroutine( _workCoroutine );
            _workCoroutine = null;
        }
    }

    public void Initialize(Transform baseLocation, ResourceView targetResource)
    {
        _targetResource = targetResource;
        _baseLocation = baseLocation;
    }

    public void Run()
    {
        if (_targetResource == null)
            WorkEnded?.Invoke(this);
        else
            _workCoroutine = StartCoroutine(Work());
    }

    private void CollectResource(Backpack backpack)
    {
        var hits = Physics.OverlapSphere(transform.position, _interactRadius);

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out ResourceView resource) && resource.Equals(_targetResource))
            {
                backpack.Pack(resource);
                return;
            }
        }
    }

    private void DropResource(Backpack backpack)
    {
        if (backpack.IsEmpty)
            return;

        var hits = Physics.OverlapSphere(transform.position, _interactRadius);

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out CommandBase commandBase))
            {
                var warehouse = commandBase.Warehouse;
                var resource = backpack.Unpack();
                warehouse.Add(resource.Data);
                resource.Hide();
                return;
            }
        }
    }

    private float GetTimeByDistance(Vector3 from, Vector3 to, float speed)
    {
        float distance = Vector3.Distance(from, to);
        return distance / speed;
    }

    private Vector3 GetHeightFixedPosition(Vector3 origin, Vector3 position)
        => new Vector3(position.x, origin.y, position.z);

    private IEnumerator Work()
    {
        _isBisy = true;
        float duration = GetTimeByDistance(_baseLocation.position, _targetResource.transform.position, _moveSpeed);
        float rotateDuration = 0.5f;
        Vector3 targetFixedHeight = GetHeightFixedPosition(transform.position, _targetResource.transform.position);
        Vector3 baseFixedHeight = GetHeightFixedPosition(transform.position, _baseLocation.position);

        transform.DOLookAt(targetFixedHeight, rotateDuration);
        yield return transform.DOMove(targetFixedHeight, duration).SetEase(Ease.Linear).WaitForCompletion();
        CollectResource(_backpack);

        transform.DOLookAt(baseFixedHeight, rotateDuration);
        yield return transform.DOMove(baseFixedHeight, duration).SetEase(Ease.Linear).WaitForCompletion();
        DropResource(_backpack);

        WorkEnded?.Invoke(this);
        _isBisy = false;
    }
}
