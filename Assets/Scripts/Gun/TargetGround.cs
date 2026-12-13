using UnityEngine;

public class TargetGround : MonoBehaviour
{
    private bool _wasHit;
    private Collider _playArea;
    private Collider _targetCollider;

    public void SetPlayArea(Collider playArea, Collider targetCollider)
    {
        _playArea = playArea;
        _targetCollider = targetCollider;
    }

    private void FixedUpdate()
    {
        if (_playArea == null || _targetCollider == null) return;

        // Когда мишень исчезает сама - Когда её коллайдер целиком вылетает за край площадки по X или Z.
        Bounds area = _playArea.bounds;
        Bounds target = _targetCollider.bounds;

        // Высоту игнорируем: мишень исчезает, когда целиком выходит за край по X или Z.
        if (target.max.x < area.min.x || target.min.x > area.max.x ||
            target.max.z < area.min.z || target.min.z > area.max.z)
        {
            Destroy(gameObject);
        }
    }

    // Флаг Если два события пришли по одной мишени до её удаления, засчитывается только первое.
    public bool TryRegisterHit()
    {
        if (_wasHit) return false;

        _wasHit = true;
        return true;
    }

    // Мишень удаляется при столкновении с объектом с тегом Ground.
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Ground")
        {
            Destroy(gameObject);
        }
    }
}
