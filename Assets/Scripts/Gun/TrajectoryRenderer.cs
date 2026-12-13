using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class TrajectoryRenderer : MonoBehaviour
{
    public int k = 0;
    [Header("Отрисовка")]
    [SerializeField] private int _pointsCount = 70;
    [SerializeField] private float _widthLine = 0.3f;

    private LineRenderer _line;

    [Header("Физика воздуха")]
    public float _mass = 1f;               
    public float _radius = 0.1f;          
    [SerializeField] private float _dragCoefficient = 0.47f; 
    [SerializeField] private float _airDensity = 1.225f;     
    [SerializeField] private Vector3 _wind = Vector3.zero;   

    [Header("Настройки импульса выстрела")]
    [SerializeField] private float _upwardForce = 5f;
    [SerializeField] private float _forwardForce = 10f;

    private float _area; 

    private void Awake()
    {
        _line = GetComponent<LineRenderer>();
        _line.useWorldSpace = true;
        _line.startWidth = _widthLine;
        _line.material = new Material(Shader.Find("Sprites/Default"));
        RecalculateArea();
    }

    private void RecalculateArea()
    {
        // Площадь сечения сферы равна πr².
        _area = Mathf.PI * _radius * _radius;
    }

    public void SetParams(float newMass, float newRadius)
    {
        _mass = Mathf.Max(0.001f, newMass);
        _radius = Mathf.Max(0.001f, newRadius);
        RecalculateArea();
    }

    public float GetDragCoefficient() => _dragCoefficient;
    public float GetAirDensity() => _airDensity;
    public Vector3 GetWind() => _wind;
    public Vector3 GetLaunchVelocity() => transform.TransformDirection(new Vector3(0f, _upwardForce, _forwardForce));

    public void DrawWithAirEulerClipped(Vector3 startPosition, Vector3 startVelocity, float projectileRadius)
    {
        // Шаг расчёта совпадает с шагом физики ядра.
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

            // Складываем ускорения от гравитации и сопротивления.
            Vector3 a = Physics.gravity + drag / _mass;
            // строится дуга - сначала силы меняют скорость, потом новая скорость сдвигает точку линии. Повторяем по маленьким шагам.
            Vector3 nextV = v + a * dt;
            Vector3 nextP = p + nextV * dt;

            // Учитываем радиус ядра при проверке столкновения и обрезаем линию.
            // У ядра есть размер, поэтому оно касается земли раньше, чем до неё дошёл бы его центр.
            if (Physics.SphereCast(p, projectileRadius, (nextP - p).normalized,
                    out RaycastHit hit, (nextP - p).magnitude))
            {
                // Здесь конец линии ставится на поверхность контакта. В уроке в этой точке останавливают центр сферы.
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
        // Пересчитываем линию от объекта рендерера с его текущим поворотом.
        Vector3 initialVelocity = GetLaunchVelocity();
        DrawWithAirEulerClipped(transform.position, initialVelocity, _radius);
    }
}