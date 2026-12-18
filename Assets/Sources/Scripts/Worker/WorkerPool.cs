using System;
using UnityEngine;

public class WorkerPool : EntityPool<Worker>
{
    [SerializeField] private int _maxMorker;

    private int _activeWorkerAmount = 0;

    public event Action WorkerStatusChanged;

    public bool IsWorkerAvaiable
        => _activeWorkerAmount < _maxMorker;

    public bool IsWorkersInactive
        => _activeWorkerAmount == 0;

    public void SendWorker(Transform from, Vector3 to)
    {
        var worker = Pool.Get();
        worker.Initialize(from, to);
        worker.WorkEnded += ReleaseWorker;
        worker.gameObject.SetActive(true);
        worker.Run();
        _activeWorkerAmount++;
    }

    protected override void PoolGet(Worker entity) { }

    protected override void PoolRelease(Worker entity)
    {
        entity.WorkEnded -= ReleaseWorker;
        entity.gameObject.SetActive(false);
        _activeWorkerAmount--;

        WorkerStatusChanged?.Invoke();
    }

    private void ReleaseWorker(Worker worker)
        => Pool.Release(worker);
}
