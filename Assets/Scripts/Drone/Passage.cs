using UnityEngine;

public class Passage : MonoBehaviour
{
    // В Inspector задан список перекладин этой рамки и материал для индикации.
    [SerializeField] GameObject[] ring;
    [SerializeField] Material material;
    // Флаг разрешает подсветку. PassageFall выключает его при ударе о перекладину.
    public bool k=true;
    // Unity вызывает метод, пока коллайдер находится в триггере проёма.
    // Проверяем тег Player и флаг рамки. Вход в проём уже включает подсветку.
    // Порядок ворот, направление и выход с другой стороны эта индикация не проверяет.
    // Триггер является датчиком: физическое препятствие создают коллайдеры перекладин.
    // OnTriggerStay вызывается повторно при продолжении контакта, поэтому цвет может назначаться снова.
    // Общего счётчика в этих скриптах нет. Чистый пролёт всех рамок по порядку показывают вручную.
    private void OnTriggerStay(Collider other)
    {
        if (other.tag=="Player" && k)
        {
            for (int i = 0; i < ring.Length; i++)
            {
                ring[i].GetComponent<Renderer>().material=material;
            }
        }
    }
}
