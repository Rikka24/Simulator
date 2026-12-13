using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [Header("Префаб мишени")]
    [SerializeField] private GameObject _targetPrefab; 
    [SerializeField] private Collider _playArea;

    [Header("Настройки спавна")]
    [SerializeField] private float _spawnInterval = 3f;  
    [SerializeField] private Vector3 _spawnAreaSize = new Vector3(10f, 2f, 0f); 

    [Header("Диапазоны массы и радиуса")]
    [SerializeField] private float _minMass = 0.5f;
    [SerializeField] private float _maxMass = 5.0f;
    [SerializeField] private float _minRadius = 0.5f;
    [SerializeField] private float _maxRadius = 2.0f;

    [Header("Настройки движения (Горизонтальная скорость)")]
    [SerializeField] private float _minSpeed = 3f;
    [SerializeField] private float _maxSpeed = 8f;
    [SerializeField] private Vector3 _moveDirection = Vector3.right; 

    private float _timer;

    private void Update()
    {
        // Таймер задаёт интервал появления мишеней.
        _timer += Time.deltaTime;
        if (_timer >= _spawnInterval)
        {
            _timer = 0f;
            SpawnTarget();
        }
    }

    public void SpawnTarget()
    {
        if (_targetPrefab == null) return;

        
        Vector3 randomOffset = new Vector3(
            Random.Range(-_spawnAreaSize.x / 2f, _spawnAreaSize.x / 2f),
            Random.Range(-_spawnAreaSize.y / 2f, _spawnAreaSize.y / 2f),
            Random.Range(-_spawnAreaSize.z / 2f, _spawnAreaSize.z / 2f)
        );
        Vector3 spawnPosition = transform.position + randomOffset;

        
        GameObject target = Instantiate(_targetPrefab, spawnPosition, Quaternion.identity);

        
        // Для каждой мишени выбираем случайные массу, радиус и скорость.
        float randomMass = Random.Range(_minMass, _maxMass);
        float randomRadius = Random.Range(_minRadius, _maxRadius);
        int randomValue = Random.Range(0, 2) == 0 ? 1 : -1;
        // Почему мишени летят в разные стороны? Знак скорости выбирается случайно.
        float randomSpeed = Random.Range(_minSpeed, _maxSpeed) * randomValue;

        
        // Для коллайдера диаметра 1 масштаб 2r даёт нужный радиус.
        target.transform.localScale = Vector3.one * (randomRadius * 2f);

        
        SphereCollider collider = target.GetComponent<SphereCollider>();
        if (collider == null)
        {
            collider = target.AddComponent<SphereCollider>();
        }

        
        Rigidbody rb = target.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = target.AddComponent<Rigidbody>();
        }

        // Назначаем случайную массу физическому телу мишени.
        rb.mass = randomMass;

        if (target.TryGetComponent(out TargetGround targetGround))
        {
            targetGround.SetPlayArea(_playArea, collider);
        }

        
        QuadraticDrag drag = target.GetComponent<QuadraticDrag>();
        if (drag != null)
        {
            Vector3 initialVelocity = _moveDirection.normalized * randomSpeed;
            drag.SetPhysicalParams(randomMass, randomRadius, drag._dragCoefficient, drag._airDensity, drag._wind, initialVelocity);
        }
        else
        {
            
            rb.linearVelocity = _moveDirection.normalized * randomSpeed;
        }

        // Почему мишень не падает? В Gun спавнер отключает ей гравитацию после настройки скорости.
        if (_playArea != null) rb.useGravity = false;
    }

    private void OnDrawGizmosSelected()
    {
        
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, _spawnAreaSize);
    }
}