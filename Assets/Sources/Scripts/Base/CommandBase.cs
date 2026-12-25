using UnityEngine;

public class CommandBase : MonoBehaviour
{
    [SerializeField] private WorkerBarrack _workerBarrack;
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
        if (_workerBarrack.TryGetAvaiableWorker(out Worker worker))
        {
            var resource = _scaner.GetAvaiableResouce();
            
            if (resource != null)
            {
                worker.Initialize(transform, resource);
                worker.Run();
            }
        }
    }

    private void ShowResources(Resource stack)
    {
        Debug.Log($"{stack.Type}: {stack.Quantity}");
    }
}