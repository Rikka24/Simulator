using UnityEngine;
using UnityEngine.UI;

namespace SimulationCourse
{
    public sealed class DroneHud : MonoBehaviour
    {
        [SerializeField] private GateCourse course;
        [SerializeField] private Text gateCount;
        [SerializeField] private Text timer;

        private int lastPassed = -1;
        private int lastTime = -1;

        private void LateUpdate()
        {
            if (lastPassed != course.Passed)
            {
                lastPassed = course.Passed;
                gateCount.text = $"{lastPassed} / {course.Total}";
            }

            // Момент старта и финиша определяет GateCourse.
            int hundredths = Mathf.RoundToInt(course.Elapsed * 100f);
            if (lastTime == hundredths) return;
            lastTime = hundredths;
            timer.text = $"{hundredths / 6000:00}:{hundredths / 100 % 60:00}.{hundredths % 100:00}";
        }
    }
}
