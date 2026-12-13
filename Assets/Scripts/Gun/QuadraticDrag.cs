using UnityEngine;

public class QuadraticDrag : MonoBehaviour
{
    public float _mass = 1f;
    public float _radius = 0.1f;
    public float _dragCoefficient = 0.47f;
    public float _airDensity = 1.225f;
    public Vector3 _wind =Vector3.zero;
    private Rigidbody _rb;
    private float _area;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _area = _radius*_radius * Mathf.PI;
    }

    private void FixedUpdate()
    {
        // Сопротивление зависит от скорости ядра относительно воздуха.
        Vector3 vRel = _rb.linearVelocity - _wind;
        // Что меняет ветер? Сопротивление зависит от скорости ядра относительно воздуха, поэтому из скорости ядра вычитаем скорость ветра.
        float speed = vRel.magnitude;
        if (speed < 1e-6f) return;

        // Сила направлена против относительной скорости и растёт как её квадрат.
        // Если радиус вдвое больше, площадь и сила сопротивления при той же скорости вчетверо больше.
        Vector3 drag = -0.5f * _airDensity * _dragCoefficient * _area * speed * vRel;
        // Почему тяжёлое ядро меньше тормозится? Unity делит силу на массу: при той же силе двойная масса даёт половину ускорения.
        _rb.AddForce(drag, ForceMode.Force);
    }

    // Передаём параметры превью в Rigidbody и в расчёт сопротивления.
    public void SetPhysicalParams(float m, float r, float cd, float rho, Vector3 wind, Vector3 initialVelocity)
    {
        if (_rb == null)
        {
            _rb = GetComponent<Rigidbody>();
        }
        _mass = Mathf.Max(0.001f, m);
        _radius = Mathf.Max(0.001f, r);
        _dragCoefficient = Mathf.Max(0f, cd);
        _airDensity = Mathf.Max(0f, rho);
        _wind = wind;

        _rb.mass = _mass;
        _rb.linearDamping = 0f;
        _rb.useGravity = true;
        _rb.linearVelocity = initialVelocity;
        _area = Mathf.PI * _radius * _radius;
    }
}
