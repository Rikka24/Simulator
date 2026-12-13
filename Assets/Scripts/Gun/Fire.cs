using UnityEngine;
using UnityEngine.InputSystem;

public class Fire : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private TrajectoryRenderer _trajectoryRenderer;
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _muzzle;               

    [Header("Диапазоны случайных значений для следующего ядра")]
    [SerializeField] private float _minMass = 0.5f;
    [SerializeField] private float _maxMass = 5.0f;
    [SerializeField] private float _minRadius = 0.1f;
    [SerializeField] private float _maxRadius = 0.7f;

    // Space запускает выстрел в момент нажатия.
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ShootAndRandomizeNext();
        }
    }

    private int _shots;
    private int _hits;


    public void RegisterHit()
    {
        _hits++;
    }

    //OnGUI() берёт _shots и _hits и рисует надпись «Выстрелы / Попадания».
    // Счёт на экране - Fire добавляет выстрел при создании ядра, Destruction сообщает о попадании.
    private void OnGUI()
    {
        GUI.Box(new Rect(12, 12, 200, 30), $"Выстрелы: {_shots}    Попадания: {_hits}");
    }


    // Почему линия показывает именно следующее ядро - При выстреле берём готовые массу и радиус из линии, затем выбираем новые.
    public void ShootAndRandomizeNext()
    {
        if (_projectilePrefab == null || _muzzle == null || _trajectoryRenderer == null) return;

        GameObject core = Instantiate(_projectilePrefab, _muzzle.position, _muzzle.rotation); //созд ядро
        if (core.TryGetComponent(out Destruction impact))
        {
            impact.SetOwner(this);
        }
        _shots++; //счетчик выстрела

     
        float currentRadius = _trajectoryRenderer._radius;
        core.transform.localScale = Vector3.one * (currentRadius * 2f);

        var drag = core.GetComponent<QuadraticDrag>();
        if (drag != null)
        {
            
            // Ядро получает параметры и начальную скорость из превью.
            drag.SetPhysicalParams(
                _trajectoryRenderer._mass,
                _trajectoryRenderer._radius,
                _trajectoryRenderer.GetDragCoefficient(),
                _trajectoryRenderer.GetAirDensity(),
                _trajectoryRenderer.GetWind(),
                _trajectoryRenderer.GetLaunchVelocity()
            );
        }

        
        // После выстрела выбираем пару для следующего ядра и обновляем линию.
        // Когда числа становятся случайными - После выстрела. Первая пара в этой версии берётся из Inspector.
        float nextMass = Random.Range(_minMass, _maxMass);
        float nextRadius = Random.Range(_minRadius, _maxRadius);

        
        _trajectoryRenderer.SetParams(nextMass, nextRadius);
    }
}