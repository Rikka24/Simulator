using System.ComponentModel.Design.Serialization;
using UnityEngine;

public class PassageFall : MonoBehaviour
{
    // Материал ошибки назначается в Inspector на каждой перекладине.
    [SerializeField] Material material;
    // Это событие физического столкновения с перекладиной. Триггер проёма
    // обрабатывается отдельно в Passage.
    // Удар блокирует дальнейшую подсветку успеха у этой рамки до перезапуска сцены.
    // Если триггер уже перекрасил рамку, столкновение поменяет цвет только задетой перекладины.
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag=="Player")
        {
            // Перекрашиваем задетую перекладину. Остальные детали сохраняют свои материалы.
            this.gameObject.GetComponent<Renderer>().material=material;
            // Корень этой иерархии — рамка с Passage. Сбрасываем разрешение на подсветку,
            // чтобы триггер не перекрасил рамку как пройденную после удара.
            this.transform.root.GetComponent<Passage>().k=false;
        }
    }
}
