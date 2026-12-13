using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Цель для слежения")]
    [SerializeField] private Transform _target;
    [SerializeField] private Vector3 _targetOffset = new Vector3(0, 1.5f, 0);

    [Header("Настройки вращения мышью")]
    [SerializeField] private float _mouseSensitivity = 0.15f;
    [SerializeField] private float _minPitch = -15f;     
    [SerializeField] private float _maxPitch = 70f;      

    [Header("Расстояние и Зум")]
    [SerializeField] private float _distance = 7f;
    [SerializeField] private float _zoomSpeed = 2f;
    [SerializeField] private float _minDistance = 3f;
    [SerializeField] private float _maxDistance = 15f;

    private float _yaw = 0f;
    private float _pitch = 20f;

    private void Start()
    {
        Vector3 angles = transform.eulerAngles;
        _yaw = angles.y;
        _pitch = angles.x;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Мышь вращает камеру вокруг пушки, колёсико меняет расстояние.
    // Как работает камера? Мышь двигает её вокруг пушки, а колёсико меняет расстояние.
    private void LateUpdate()
    {
        if (_target == null || Mouse.current == null) return;


        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        _yaw += mouseDelta.x * _mouseSensitivity;
        _pitch -= mouseDelta.y * _mouseSensitivity;
        _pitch = Mathf.Clamp(_pitch, _minPitch, _maxPitch);

        float scroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            _distance -= (scroll / 120f) * _zoomSpeed;
            _distance = Mathf.Clamp(_distance, _minDistance, _maxDistance);
        }


        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3 focusPoint = _target.position + _targetOffset;
        Vector3 position = focusPoint - (rotation * Vector3.forward * _distance);

        transform.rotation = rotation;
        transform.position = position;
    }
}