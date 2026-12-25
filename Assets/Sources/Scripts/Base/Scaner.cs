using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scaner : MonoBehaviour
{
    [SerializeField] private float _scanRadius = 50f;
    [SerializeField] private float _scanCooldown = 5f;
    [SerializeField] private float _scanDuration = 3f;

    private List<ResourceView> _scannedResources;
    private ResourceProvider _resourceProvider;
    private Coroutine _scanCoroutine;

    private void Awake()
    {
        _resourceProvider = new ResourceProvider();
    }

    private void OnEnable()
    {
        _scanCoroutine = StartCoroutine(StartScanning(_scanCooldown));
    }

    private void OnDisable()
    {
        if (_scanCoroutine != null)
        {
            StopCoroutine(_scanCoroutine);
            _scanCoroutine = null;
        }
    }

    public ResourceView GetAvaiableResouce()
    {
        if (_resourceProvider == null)
            return null;

        return _resourceProvider.GetAvaiableResourcePosition();
    }

    private void Scan()
    {
        if (_scannedResources == null)
            _scannedResources = new List<ResourceView>();

        _scannedResources = GetScannedResoures(_scanRadius);
        _resourceProvider.AddNewResources(_scannedResources);
    }

    private List<ResourceView> GetScannedResoures(float scanRadius)
    {
        var scannedResources = new List<ResourceView>();

        var hits = Physics.OverlapSphere(transform.position, scanRadius);

        foreach (var hit in hits)
            if (hit.TryGetComponent(out ResourceView resource))
                scannedResources.Add(resource);

        return scannedResources;
    }

    private IEnumerator StartScanning(float cooldown)
    {
        var delay = new WaitForSeconds(cooldown);
        var scanDuration = new WaitForSeconds(_scanDuration);
        bool isScanning = true;

        while (isScanning)
        {
            Debug.Log("Scanning...");
            yield return scanDuration;
            Scan();
            yield return delay;
        }
    }
}
