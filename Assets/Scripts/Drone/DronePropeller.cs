using UnityEngine;

namespace SimulationCourse
{
    public sealed class DronePropeller : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = 720f;

        private void Update()
        {
            transform.Rotate(Vector3.up, degreesPerSecond * Time.deltaTime, Space.Self);
        }
    }
}
