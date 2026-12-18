using UnityEngine;

public class CameraTarget : MonoBehaviour
{
    [SerializeField] private float _minXZone;
    [SerializeField] private float _maxXZone;
    [SerializeField] private float _minZZone;
    [SerializeField] private float _maxZZone;

    public void SetPosition(Vector3 direction, float delta)
    {
        Vector3 destinationPosition = transform.position + direction;
        Vector3 fixedPosition = new Vector3(
            Mathf.Clamp(destinationPosition.x, _minXZone, _maxXZone),
            destinationPosition.y,
            Mathf.Clamp(destinationPosition.z, _minZZone, _maxZZone));

        transform.position = Vector3.MoveTowards(transform.position, fixedPosition, delta);
    }
}
