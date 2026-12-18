using UnityEngine;

[RequireComponent(typeof(PlayerInput))]
public class MapNavigator : MonoBehaviour
{
    [SerializeField] private CameraMover _cameraMover;

    private PlayerInput _playerInput;

    private void Awake()
    {
        _playerInput = new PlayerInput();
    }

    private void OnEnable()
    {
        _playerInput.Enable();
    }

    private void OnDisable()
    {
        _playerInput.Disable();
    }

    private void Update()
    {
        SetInputDirection(_playerInput.Navigation.CameraMove.ReadValue<Vector2>());
    }

    private void SetInputDirection(Vector2 direction)
    {
        _cameraMover.SetDirection(direction);
    }
}
