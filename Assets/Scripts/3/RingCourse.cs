using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class RingCourse : MonoBehaviour
    {
        [SerializeField] private Collider[] rings;
        [SerializeField] private Color nextColor = Color.yellow;
        [SerializeField] private Color passedColor = Color.green;

        private int _next;
        private float _startTime;

        private void Start()
        {
            // Откуда идёт время - С начала работы сцены, а не с пролёта первого кольца.
            _startTime = Time.time;
            HighlightNext();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (rings == null || _next >= rings.Length) return;
            // Что будет, если пропустить кольцо? Следующее не засчитается, пока не пройдёшь нужное по порядку.
            if (other != rings[_next]) return;

            Paint(rings[_next], passedColor);
            _next++;
            Debug.Log($"Кольцо {_next}/{rings.Length}, время {Time.time - _startTime:F1} с");

            if (_next == rings.Length)
                Debug.Log($"Трасса пройдена за {Time.time - _startTime:F1} с");
            else
                HighlightNext();
        }

        private void HighlightNext()
        {
            if (rings != null && _next < rings.Length) Paint(rings[_next], nextColor);
        }

        private static void Paint(Collider ring, Color color)
        {
            Renderer renderer = ring.GetComponentInParent<Renderer>();
            if (renderer != null)
                renderer.material.color = color;
        }
    }
}
