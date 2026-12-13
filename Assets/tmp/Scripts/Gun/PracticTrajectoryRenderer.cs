using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class PracticTrajectoryRenderer : MonoBehaviour
{
    [Header("Отрисовка")]
    [SerializeField] private int _pointsCount = 30;
    [SerializeField] private float _timeStep = 0.1f;
    [SerializeField] private float _widthLine = 0.1f;

    private LineRenderer _line;

    [Header("Физика воздуха")]
    [SerializeField] private float _mass = 1f;              // кг
    [SerializeField] private float _radius = 0.1f;           // м
    [SerializeField] private float _dragCoefficient = 0.47f; // сфера
    [SerializeField] private float _airDensity = 1.225f;     // кг/м^3
    [SerializeField] private Vector3 _wind = Vector3.zero;   // м/с

    private float _area; // ? r?

    [Header("Настройки выстрела")]
    [SerializeField] private float _forwardForce = 10f; // Начальная скорость вперёд
    [SerializeField] private float _upwardForce = 5f;   // Начальная скорость вверх

    private void Awake()
    {
        _line = GetComponent<LineRenderer>();
        //_line.useWorldSpace = true;
        _line.startWidth = _widthLine;
        _line.material = new Material(Shader.Find("Sprites/Default"));
        _area = Mathf.Pow(_radius, 2f) * Mathf.PI;
    }

    //public void DrawVacuum(Vector3 startPosition, Vector3 startVelocity)
    //{
    //    if (_pointsCount < 2) _pointsCount = 2;
    //    _line.positionCount = _pointsCount;

    //    for (int i = 0; i < _pointsCount; i++)
    //    {
    //        float t = i * _timeStep;
    //        Vector3 p = startPosition + startVelocity * t + 0.5f * Physics.gravity * (t * t);
    //        _line.SetPosition(i, p);
    //    }
    //}

    //// Превью считаем ТЕМ ЖЕ шагом, что и Rigidbody, иначе дуги разойдутся
    //public void DrawWithAirEuler(Vector3 startPosition, Vector3 startVelocity)
    //{
    //    float dt = Time.fixedDeltaTime; // было: отдельное поле _timeStep = 0.1f
    //    Vector3 p = startPosition;
    //    Vector3 v = startVelocity;
    //    _line.positionCount = _pointsCount;

    //    for (int i = 0; i < _pointsCount; i++)
    //    {
    //        _line.SetPosition(i, p);
    //        Vector3 vRel = v - _wind;
    //        float speed = vRel.magnitude;
    //        Vector3 drag = speed > 1e-6f
    //            ? (-0.5f * _airDensity * _dragCoefficient * _area * speed) * vRel
    //            : Vector3.zero;

    //        Vector3 a = Physics.gravity + drag / _mass;
    //        v += a * dt;
    //        p += v * dt;
    //    }
    //}

    // Обрезаем превью по первому столкновению, чтобы дуга не «протыкала» землю/стены
    public void DrawWithAirEulerClipped(Vector3 startPosition, Vector3 startVelocity, float projectileRadius)
    {
        float dt = Time.fixedDeltaTime;
        Vector3 p = startPosition;
        Vector3 v = startVelocity;
        int count = 0;
        _line.positionCount = _pointsCount;
        for (int i = 0; i < _pointsCount; i++)
        {
            Vector3 vRel = v - _wind;
            float speed = vRel.magnitude;
            Vector3 drag = speed > 1e-6f
                ? (-0.5f * _airDensity * _dragCoefficient * _area * speed) * vRel
                : Vector3.zero;
            Vector3 a = Physics.gravity + drag / _mass;
            Vector3 nextV = v + a * dt;
            Vector3 nextP = p + nextV * dt;

            if (Physics.SphereCast(p, projectileRadius, (nextP - p).normalized,
                    out RaycastHit hit, (nextP - p).magnitude))
            {
                _line.SetPosition(count++, hit.point);
                break;
            }

            _line.SetPosition(count++, p);
            p = nextP;
            v = nextV;
        }

        _line.positionCount = count;
    }
    private void FixedUpdate()
    {
        // Переводим локальный вектор скорости (вперед и вверх) в мировую систему координат пушки
        Vector3 localVelocity = new Vector3(0f, _upwardForce, _forwardForce);
        Vector3 worldVelocity = transform.TransformDirection(localVelocity);

        // Отрисовываем траекторию с учётом поворота объекта
        DrawWithAirEulerClipped(transform.position, worldVelocity, _radius);
    }
}



