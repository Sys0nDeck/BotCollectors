using UnityEngine;

public class CommandBase : MonoBehaviour
{
    [SerializeField] private WorkerPool _workerPool;
    [SerializeField] private Scaner _scaner;

    private Warehouse _warehouse;

    public Warehouse Warehouse => _warehouse;

    private void Awake()
    {
        _warehouse = new Warehouse();
    }

    private void OnEnable()
    {
        _warehouse.ResourceValueChanged += ShowResources;
    }

    private void OnDisable()
    {
        _warehouse.ResourceValueChanged -= ShowResources;
    }

    private void Update()
    {
        SendWorker();
    }

    private void SendWorker()
    {
        if (_workerPool.IsWorkerAvaiable == false)
            return;

        var resource = _scaner.GetAvaiableResourcePosition();

        if (resource != Vector3.zero)
            _workerPool.SendWorker(transform, resource);
        else if (_workerPool.IsWorkersInactive)
            _scaner.Scan();
    }

    private void ShowResources(ResourceStack stack)
    {
        Debug.Log($"{stack.Type}: {stack.Quantity}");
    }
}