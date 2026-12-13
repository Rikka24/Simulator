using UnityEngine;
using UnityEngine.InputSystem;

public class DroneManualAttitude : MonoBehaviour
{
    [SerializeField, Min(0f)] private float pitchAcceleration = 4f;
    [SerializeField, Min(0f)] private float rollAcceleration = 4f;
    [SerializeField, Min(0f)] private float yawAcceleration = 2f;

    private Rigidbody _body;

    private void Awake()
    {
        _body = GetComponent<Rigidbody>();
    }

    // Ручное управление задаёт угловое ускорение, а физика Rigidbody меняет ориентацию.
    // W даёт наклон носом вниз: локальная ось тяги наклоняется вперёд, вдоль направления полёта.
    // На одной оси встречные клавиши взаимно компенсируются, разные оси работают одновременно.
    private void FixedUpdate()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        // Pitch — тангаж, поворот вокруг локальной X. W опускает нос, S поднимает.
        float pitch = (keyboard.wKey.isPressed ? 1f : 0f)
            - (keyboard.sKey.isPressed ? 1f : 0f);
        // Roll — крен, поворот вокруг продольной оси Z. A и D наклоняют корпус в стороны.
        float roll = (keyboard.aKey.isPressed ? 1f : 0f)
            - (keyboard.dKey.isPressed ? 1f : 0f);
        // Yaw — рыскание, разворот вокруг локальной вертикали Y. Управляется Q и E.
        float yaw = (keyboard.eKey.isPressed ? 1f : 0f)
            - (keyboard.qKey.isPressed ? 1f : 0f);

        // Vector3 принимает компоненты по X, Y, Z, поэтому порядок здесь: pitch, yaw, roll.
        Vector3 angularAcceleration = new Vector3(
            pitch * pitchAcceleration,
            yaw * yawAcceleration,
            roll * rollAcceleration);
        // Момент прикладывается в локальных осях корпуса. Когда клавишу отпускают,
        // ручное ускорение пропадает, а накопленную угловую скорость гасит стабилизация и затухание.
        _body.AddRelativeTorque(angularAcceleration, ForceMode.Acceleration);
    }
}
