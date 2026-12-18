using UnityEngine;

public class CameraMover : MonoBehaviour
{
    [SerializeField] private CameraTarget _cameraTarget;
    [SerializeField] private float _cameraSpeed = 10f;

    private Vector2 _moveDirection;

    private void Update()
    {
        Move(_moveDirection);
    }

    public void SetDirection(Vector2 moveDirection)
    {
        _moveDirection = moveDirection;
    }

    private void Move(Vector3 direction)
    {
        if (_moveDirection == Vector2.zero)
            return;

        var targetDirection = CameraToTargetDirection(direction);
        _cameraTarget.SetPosition(targetDirection, _cameraSpeed);
    }

    private Vector3 CameraToTargetDirection(Vector3 cameraDirection)
    {
        var direction = transform.TransformDirection(cameraDirection);
        var cameraTargetDirection = Vector3.Normalize(new Vector3(direction.x, 0f, direction.z));

        return cameraTargetDirection;
    }
}
