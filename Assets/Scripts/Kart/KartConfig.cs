using UnityEngine;

namespace SimulationCourse
{
    [CreateAssetMenu(menuName = "SimulationCourse/Kart Config")]
    public sealed class KartConfig : ScriptableObject
    {
        [Header("Chassis & tyres")]
        [Min(1f)] public float mass = 220f;
        [Min(0f)] public float frictionCoefficient = 1f;
        [Min(0f)] public float frontLateralStiffness = 400f;
        [Min(0f)] public float rearLateralStiffness = 500f;
        [Min(0f)] public float rollingResistance = 2f;
        [Range(0f, 60f)] public float maxSteerAngle = 30f;

        [Header("Engine & drivetrain")]
        public AnimationCurve torqueCurve = new AnimationCurve(
            new Keyframe(1000f, 25f),
            new Keyframe(3000f, 38f),
            new Keyframe(5000f, 40f),
            new Keyframe(6500f, 35f),
            new Keyframe(8000f, 15f));
        [Min(0.01f)] public float flywheelInertia = 0.2f;
        [Min(2000f)] public float maxRpm = 8000f;
        [Min(0.1f)] public float gearRatio = 12f;
        [Min(0.05f)] public float wheelRadius = 0.3f;
    }
}
