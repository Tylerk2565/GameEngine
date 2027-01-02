using OpenTK.Mathematics;

namespace GameEngine.Scene.Components
{
    public sealed class Rotator : Component
    {
        public Vector3 Axis { get; }
        public float SpeedDegrees { get; set; }
        private float _rotationRadians;

        public Rotator (Vector3 axis, float speedDegrees) 
        { 
            if (axis.LengthSquared == 0f)
                throw new ArgumentException("Axis cannot be zero.", nameof(axis));

            Axis = Vector3.Normalize(axis);
            SpeedDegrees = speedDegrees;
        }

        public override void Update(float deltaTime)
        {
            _rotationRadians += MathHelper.DegreesToRadians(SpeedDegrees) * deltaTime;

            Quaternion rotation = Quaternion.FromAxisAngle(Axis, _rotationRadians);

            GameObject.Transform.Rotation = rotation;
        }
    }
}