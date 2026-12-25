using System.Collections.Generic;
using UnityEngine;

public class WorkerBarrack : MonoBehaviour
{
    [SerializeField] private Worker _workerPrefab;
    [SerializeField] private int _workerAmount;

    private List<Worker> _workers;

    private void Awake()
    {
        _workers = new List<Worker>();
    }

    private void Start()
    {
        AddWorker(_workerAmount);
    }

    public void SetWorkerAmount(int amount)
    {
        _workerAmount = amount;
    }

    public bool TryGetAvaiableWorker(out Worker worker)
    {
        worker = null;

        foreach (Worker avaiableWorker in _workers)
        {
            if (avaiableWorker.IsBisy == false)
            {
                worker = avaiableWorker;
                return true;
            }
        }

        return false;
    }

    private void AddWorker(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            var worker = Instantiate(_workerPrefab);
            worker.transform.PlaceOnSurface(transform.position);
            _workers.Add(worker);
        }
    }
}
