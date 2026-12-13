using UnityEngine;

public class Destruction : MonoBehaviour
{
    private Collider _collider;
    private Fire _owner;
    private bool _hasHit;

    private void Awake()
    {
        _collider = GetComponent<Collider>();
    }

    public void SetOwner(Fire owner)
    {
        _owner = owner;
    }

    // Касание Target удаляет мишень и ядро, касание Ground выключает триггер.
    private void OnTriggerEnter(Collider other)
    {
        TryHitTarget(other);
        if (other.CompareTag("Ground"))
        {
            _collider.isTrigger = false;
        }
    }

    // После выключения триггера попадание обрабатывается обычным столкновением.
    private void OnCollisionEnter(Collision collision)
    {
        TryHitTarget(collision.collider);
    }

    private void TryHitTarget(Collider other)
    {
        // одно ядро не дает 2 попадания - После первого засчитанного касания оно перестаёт обрабатывать новые.
        if (_hasHit) return;

        Rigidbody targetBody = other.attachedRigidbody;
        GameObject target = targetBody != null ? targetBody.gameObject : other.gameObject;
        // Почему земля не даёт очков - Счёт меняется только при касании объекта с меткой Target.
        if (!target.CompareTag("Target")) return;

        // Destroy срабатывает позже, поэтому отмечаем попадание сразу.
        if (target.TryGetComponent(out TargetGround targetState) && !targetState.TryRegisterHit())
        {
            return;
        }

        _hasHit = true;
        if (_owner != null) _owner.RegisterHit(); //отправляет очко в Fire, затем ядро и мишень удаляются.
        Destroy(target);
        Destroy(gameObject);
    }
}
