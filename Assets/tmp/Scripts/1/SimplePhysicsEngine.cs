using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(ForceVisual))]
public class SimplePhysicsEngine : MonoBehaviour
{
    [Header("Физические параметры")]
    [SerializeField] private float _mass = 1f;
    [SerializeField] private Vector3 _velocity = Vector3.zero;
    [SerializeField] private bool _useGravity = true;
    [SerializeField] private float _dragCoefficient = 0.1f;

    [Header("Управление")]
    [SerializeField] private float _thrustForce = 10f;

    [Header("Постоянные силы")]
    [SerializeField] private Vector3 _windForce = new Vector3(5, 0, 0);
    [SerializeField] private Vector3 _magneticForce = new Vector3(0, 3, 0);

    private Vector3 _netForce;
    private ForceVisual _visualizer;
    private Vector3 _previousPosition;

    public enum IntegrationMethod { Euler, Verlet }
    public IntegrationMethod Method = IntegrationMethod.Euler;

    private void Start()
    {
        _visualizer = GetComponent<ForceVisual>();
        _previousPosition = transform.position - _velocity * Time.fixedDeltaTime;
    }
    private void ApplyForce(Vector3 force, Color color, string name)
    {
        _netForce += force;
        _visualizer.AddForce(force, color, name);
    }

    private void FixedUpdate()
    {
        _netForce = Vector3.zero;
        _visualizer.Forces.Clear();

        // 1. Гравитация
        if (_useGravity)
        {
            Vector3 gravity = Vector3.down * (9.81f * _mass);
            ApplyForce(gravity, Color.yellow, "Gravity");
        }

        // 2. Сопротивление воздуха
        if (_velocity.magnitude > 0.01f)
        {
            Vector3 drag = -_velocity.normalized * (_dragCoefficient * _velocity.sqrMagnitude);
            ApplyForce(drag, Color.cyan, "Drag");
        }

        // 3. Постоянные силы
        ApplyForce(_windForce, Color.blue, "Wind");
        ApplyForce(_magneticForce, Color.magenta, "Magnetic");

        // 4. Ускорение (второй закон Ньютона)
        Vector3 acceleration = _netForce / _mass;

        // 5. Интегрирование — см. IntegrateMotion
        // 6. Визуализация результирующей
        _visualizer.AddForce(_netForce, Color.white, "NET FORCE");

        if (Keyboard.current.wKey.isPressed)
            ApplyForce(Vector3.forward * _thrustForce, Color.red, "Thrust_Forward");
        if (Keyboard.current.sKey.isPressed)
            ApplyForce(Vector3.back * _thrustForce, Color.red, "Thrust_Back");
        if (Keyboard.current.aKey.isPressed)
            ApplyForce(Vector3.left * _thrustForce, Color.red, "Thrust_Left");
        if (Keyboard.current.dKey.isPressed)
            ApplyForce(Vector3.right * _thrustForce, Color.red, "Thrust_Right");
        if (Keyboard.current.spaceKey.isPressed)
            ApplyForce(Vector3.up * (_thrustForce * 2), Color.magenta, "Jump");

        acceleration = _netForce / _mass;
        IntegrateMotion(acceleration);
    }
    private void IntegrateMotion(Vector3 acceleration)
    {
        switch (Method)
        {
            case IntegrationMethod.Euler:
                _velocity += acceleration * Time.fixedDeltaTime;
                transform.position += _velocity * Time.fixedDeltaTime;
                break;

            case IntegrationMethod.Verlet:
                Vector3 newPos = 2 * transform.position - _previousPosition
                    + acceleration * (Time.fixedDeltaTime * Time.fixedDeltaTime);
                _previousPosition = transform.position;
                transform.position = newPos;
                _velocity = (transform.position - _previousPosition) / Time.fixedDeltaTime;
                break;
        }
    }
}