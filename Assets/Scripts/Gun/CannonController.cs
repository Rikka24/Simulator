using UnityEngine;
using UnityEngine.InputSystem;

public class CannonController : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] Transform _camera;
    [SerializeField] private float _rotationSpeed = 60f; 
    private void Awake()
    {
        rb=GetComponent<Rigidbody>();
    }

    [Header("Настройки Raycast")]
    [SerializeField] private float _rayDistance = 1.1f; 
    [SerializeField] private LayerMask _groundMask;    

    [Header("Визуализация")]
    [SerializeField] private bool _showDebugRay = true;

    // Луч вниз проверяет слой земли перед движением.
    // Как пушка узнаёт, что стоит на земле? Пускает короткий невидимый луч вниз.
    public bool IsGrounded()
    {
        
        Vector3 origin = transform.position;

        
        bool grounded = Physics.Raycast(origin, Vector3.down, _rayDistance, _groundMask);

        
        if (_showDebugRay)
        {
            Color rayColor = grounded ? Color.green : Color.red;
            Debug.DrawRay(origin, Vector3.down * _rayDistance, rayColor);
        }

        return grounded;
    }
    // WASD задают направление относительно камеры, компоненту Y обнуляем.
    // Почему пушка не едет вверх? Мы берём направление от камеры, но убираем его составляющую по высоте.
    public Vector3 GetDirection()
    {
        Vector3 dir = Vector3.zero;
        if (Keyboard.current.wKey.isPressed)
        {
            dir += _camera.forward;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            dir -= _camera.forward;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            dir -= _camera.right;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            dir += _camera.right;
        }
        dir = new Vector3(dir.x, 0, dir.z);
        dir = dir.normalized;

        return dir;
    }
    // Q/E поворачивают пушку вокруг Y, скорость задаётся на земле.
    private void FixedUpdate()
    {
        
        if (Keyboard.current != null)
        {
            float turnInput = 0f;
            if (Keyboard.current.qKey.isPressed) turnInput -= 1f; 
            if (Keyboard.current.eKey.isPressed) turnInput += 1f; 

            transform.Rotate(Vector3.up, turnInput * _rotationSpeed * Time.deltaTime);
        }
        if (IsGrounded())
        {
            rb.linearVelocity= GetDirection()*5f;
        }
    }
}
