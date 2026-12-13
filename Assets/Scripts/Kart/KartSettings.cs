using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(KartController))]
    public sealed class KartSettings : MonoBehaviour
    {
        [SerializeField] private KartConfig _config;
        [SerializeField] private Transform[] _wheelVisuals;

        private KartController _kart;
        private KartConfig _values;
        private bool _open;

        private void Start()
        {
            _kart = GetComponent<KartController>();
            // Изменения во время заезда не перезаписывают исходный ассет.
            _values = Instantiate(_config);
            Apply();
        }

        private void OnDestroy()
        {
            if (_values != null) Destroy(_values);
        }

        private void Apply()
        {
            _kart.ApplyConfig(_values);
            float r = _values.wheelRadius;
            foreach (Transform wheel in _wheelVisuals)
            {
                wheel.localPosition = Vector3.up * r;
                wheel.localScale = new Vector3(2f * r, wheel.localScale.y, 2f * r);
            }
        }

        private void OnGUI()
        {
            float scale = Mathf.Min(Screen.width / 800f, Screen.height / 460f, Mathf.Max(1f, Screen.height / 840f));
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float right = Screen.width / scale - 12f;
            if (GUI.Button(new Rect(right - 172f, 10f, 172f, 32f), _open ? "Скрыть настройки" : "Настройки картинга"))
                _open = !_open;

            if (_open)
            {
                GUI.BeginGroup(new Rect(right - 310f, 48f, 310f, 398f), GUI.skin.box);
                bool changed = false;
                int row = 0;
                void Slider(string label, ref float value, float min, float max, float step, string format)
                {
                    float y = 7f + row++ * 48f;
                    GUI.Label(new Rect(14f, y, 222f, 22f), label);
                    GUI.Label(new Rect(248f, y, 58f, 22f), value.ToString(format));
                    float next = GUI.HorizontalSlider(new Rect(15f, y + 25f, 280f, 18f), value, min, max);
                    if (next == value) return;
                    value = Mathf.Round(next / step) * step;
                    changed = true;
                }

                Slider("Сцепление μ", ref _values.frictionCoefficient, 0.1f, 2f, 0.05f, "F2");
                Slider("Жёсткость передних, Н·с/м", ref _values.frontLateralStiffness, 50, 1500, 10, "F0");
                Slider("Жёсткость задних, Н·с/м", ref _values.rearLateralStiffness, 50, 1500, 10, "F0");
                Slider("Угол руля, °", ref _values.maxSteerAngle, 5, 50, 1, "F0");
                Slider("Макс. обороты, об/мин", ref _values.maxRpm, 3000, 10000, 100, "F0");
                Slider("Инерция маховика, кг·м²", ref _values.flywheelInertia, 0.05f, 1f, 0.01f, "F2");
                Slider("Передаточное число", ref _values.gearRatio, 5f, 20f, 0.1f, "F1");
                Slider("Радиус колеса, м", ref _values.wheelRadius, 0.15f, 0.4f, 0.01f, "F2");
                GUI.EndGroup();
                if (changed) Apply();
            }
            GUI.matrix = previous;
        }
    }
}
