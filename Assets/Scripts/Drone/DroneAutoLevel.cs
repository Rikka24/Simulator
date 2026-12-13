using UnityEngine;

public class DroneAutoLevel : MonoBehaviour
{
    // returnGain задаёт силу возврата по углу, dampingGain — торможение вращения.
    [SerializeField, Min(0f)] private float returnGain = 8f;
    [SerializeField, Min(0f)] private float dampingGain = 3f;

    private Rigidbody _body;

    private void Awake()
    {
        _body = GetComponent<Rigidbody>();
    }

    // Это PD-регулятор наклона: P возвращает корпус по ошибке угла, D тормозит по угловой скорости.
    // Даже когда ошибка угла близка к нулю, корпус ещё может вращаться и пересечь горизонт.
    // Удерживаемая клавиша создаёт встречный ручной момент. После отпускания остаётся коррекция.
    // Стабилизатор управляет ориентацией, а высота и линейная скорость определяются тягой и физикой.
    private void FixedUpdate()
    {
        // Скалярное произведение <= 0 соответствует наклону от 90°.
        // Учебная модель отключает коррекцию в этом диапазоне.
        if (Vector3.Dot(transform.up, Vector3.up) <= 0f) return;

        // FromToRotation даёт кратчайший поворот от локальной вертикали корпуса
        // к мировой вертикали. Достаточно выровнять две оси up, поэтому курс не задаём.
        // Кватернион даёт ось и угол коррекции без разложения на углы Эйлера
        // и связанной с таким разложением потери независимых осей (гимбал-лока).
        Quaternion error = Quaternion.FromToRotation(transform.up, Vector3.up);
        // Нормализуем кватернион и извлекаем ось в мировых координатах.
        // Для расчёта ускорения нужен угол в радианах, а ToAngleAxis возвращает градусы.
        error = Quaternion.Normalize(error);
        error.ToAngleAxis(out float angleDegrees, out Vector3 axis);
        if (angleDegrees > 180f) angleDegrees -= 360f;

        float angleRadians = angleDegrees * Mathf.Deg2Rad;
        // ProjectOnPlane убирает из угловой скорости компонент вдоль оси up дрона.
        // Стабилизатор гасит вращение, меняющее наклон, и оставляет рыскание пилоту.
        Vector3 tiltVelocity = Vector3.ProjectOnPlane(
            _body.angularVelocity, transform.up);
        // Часть по углу тянет к горизонту, часть по скорости гасит раскачивание.
        // Без демпфирования корпус может проскочить горизонт по инерции и колебаться.
        Vector3 correction = axis * (angleRadians * returnGain)
            - tiltVelocity * dampingGain;

        // Ось коррекции и угловая скорость заданы в мировых координатах,
        // поэтому прикладываем момент через AddTorque.
        _body.AddTorque(correction, ForceMode.Acceleration);
    }
}
