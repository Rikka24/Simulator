using UnityEngine;

public class AeroSurface : MonoBehaviour
{
    [SerializeField] private Rigidbody _body;

    [Header("Геометрия")]
    [SerializeField, Min(0f)] private float _area = 8f; // С, м2

    [Header("Профиль")]
    [SerializeField] private float _liftSlope = 5f; // dCL/da, 1/рад
    [SerializeField] private float _zeroLiftAoa = -3f; // °, a при CL = 0
    [SerializeField] private float _stallAoa = 15f; // ° от нулевой подъёмной силы
    [SerializeField] private float _cd0 = 0.03f;
    [SerializeField] private float _inducedFactor = 0.06f;

    [Header("Рули")]
    [Tooltip("На сколько градусов эквивалентно изменяется угол атаки при отклонении руля на 1.")]
    [SerializeField] private float _controlAuthority;

    private float _deflection;

    public float Deflection
    {
        get => _deflection;
        set => _deflection = Mathf.Clamp(value, -1f, 1f);
    }

    public float StallDepth { get; private set; }

    private void FixedUpdate()
    {
        Vector3 position = transform.position;
        // скорость Когда самолёт поворачивает, хвост и крылья движутся иначе, чем центр корпуса.
        Vector3 velocity = _body.GetPointVelocity(position);
        float speed = velocity.magnitude;
        if (speed < 0.5f) return;

        Vector3 flowDir = velocity / speed;
        // Подъёмная сила обычного крыла она действует поперёк потока, у вертикального киля направлена вбок.
        Vector3 liftAxis = Vector3.Cross(flowDir, transform.right);
        if (liftAxis.sqrMagnitude < 1e-6f) return;
        liftAxis.Normalize();

        float aoa = AeroMath.AngleOfAttack(transform.InverseTransformDirection(velocity));
        // Рули(закрылки) меняют угол в расчёте, поэтому меняется сила. У крыла подъём равен нулю при −3°, у хвоста при 0°.
        float alpha = aoa + _deflection * _controlAuthority * Mathf.Deg2Rad - _zeroLiftAoa * Mathf.Deg2Rad;

        float cl = AeroMath.LiftCoefficient(alpha, _liftSlope, _stallAoa * Mathf.Deg2Rad, out float stallDepth);
        float cd = AeroMath.DragCoefficient(_cd0, _inducedFactor, cl, alpha, stallDepth); //сопр воздуха
        StallDepth = stallDepth;

        float qS = AeroMath.DynamicPressure(speed) * _area;
        // Одновременно поднимается и тормозит - складываются две силы: подъём поперёк движения и сопротивление против него.
        Vector3 force = liftAxis * (qS * cl) - flowDir * (qS * cd);
        // Сила ещё и поворачивает самолёт - надавить на хвост вдали от центра массы — как нажать на конец рычага.
        _body.AddForceAtPosition(force, position, ForceMode.Force);
    }

}
