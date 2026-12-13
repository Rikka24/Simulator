using UnityEngine;
using UnityEngine.InputSystem;

public class DroneLift : MonoBehaviour
{
    private Rigidbody _body;
    // Добавка к базовой тяге. Для DroneAutoLevel значение задаётся в Inspector.
    [SerializeField] float climbAcceleration;

    // Берём физическое тело корневого объекта Drone один раз при запуске.
    void Start()
    {
        _body = GetComponent<Rigidbody>();
    }


    // Проверка для защиты: при запуске из покоя высота должна оставаться почти постоянной.
    // После разгона нулевой газ сохраняет базовую тягу, а накопленная линейная скорость остаётся.
    // Сценарий не измеряет высоту и не корректирует её по обратной связи.
    // Space добавляет climbAcceleration к базовой тяге, левый Ctrl вычитает.
    private void FixedUpdate()
    {
        // FixedUpdate выполняется с шагом физики. Пока клавиши отпущены, команда газа равна нулю.
        Keyboard keyboard = Keyboard.current;
        float climb = 0f;

        if (keyboard != null)
        {
            if (keyboard.spaceKey.isPressed) climb += 1f;
            if (keyboard.leftCtrlKey.isPressed) climb -= 1f;
        }

        // Висение на старте: при climb = 0 ускорение тяги равно -Physics.gravity.y.
        // У горизонтального дрона тяга компенсирует гравитацию. Max ограничивает тягу снизу нулём.
        float acceleration = Mathf.Max(0f, -Physics.gravity.y + climb * climbAcceleration);
        // AddRelativeForce направляет тягу вдоль локальной +Y корпуса.
        // При наклоне появляется горизонтальная составляющая, а вертикальная уменьшается.
        // Поэтому дрон движется вперёд или вбок и может терять высоту.
        // ForceMode.Acceleration задаёт ускорение независимо от массы Rigidbody.
        _body.AddRelativeForce(Vector3.up * acceleration, ForceMode.Acceleration);
    }
}
