using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

public class Worker : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private Backpack _backpack;

    private Vector3 _targetPosition;
    private Transform _baseLocation;
    private float _interactRadius = 3f;
    private Coroutine _workCoroutine;

    private void OnEnable()
    {
        if (_baseLocation == null)
            return;

        transform.position = _baseLocation.position;
    }

    private void OnDisable()
    {
        if (_workCoroutine != null)
        {
            StopCoroutine( _workCoroutine );
            _workCoroutine = null;
        }
    }

    public event Action<Worker> WorkEnded;

    public void Initialize(Transform baseLocation, Vector3 targetPosition)
    {
        _targetPosition = targetPosition;
        _baseLocation = baseLocation;
    }

    public void Run()
    {
        if (_targetPosition == null)
            WorkEnded?.Invoke(this);
        else
            _workCoroutine = StartCoroutine(Work());
    }

    private void CollectResource(Backpack backpack)
    {
        var hits = Physics.OverlapSphere(transform.position, _interactRadius);

        foreach (var hit in hits)
            if (hit.TryGetComponent(out Resource resource))
            {
                backpack.Pack(resource);
                return;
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
        float duration = GetTimeByDistance(_baseLocation.position, _targetPosition, _moveSpeed);
        float rotateDuration = 0.5f;
        Vector3 targetFixedHeight = GetHeightFixedPosition(transform.position, _targetPosition);
        Vector3 baseFixedHeight = GetHeightFixedPosition(transform.position, _baseLocation.position);

        transform.DOLookAt(targetFixedHeight, rotateDuration);
        yield return transform.DOMove(targetFixedHeight, duration).SetEase(Ease.Linear).WaitForCompletion();
        CollectResource(_backpack);

        transform.DOLookAt(baseFixedHeight, rotateDuration);
        yield return transform.DOMove(baseFixedHeight, duration).SetEase(Ease.Linear).WaitForCompletion();
        DropResource(_backpack);

        WorkEnded?.Invoke(this);
    }
}
