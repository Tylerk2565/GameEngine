using OpenTK.Mathematics;

namespace GameEngine.Scene
{
    public class Camera
    {
        public Transform Transform { get; } = new();
        public float FieldOfViewDegrees { get; set; } = 45f;
        public float NearClip { get; set; } = 0.1f;
        public float FarClip { get; set; } = 100f;

        public Matrix4 GetViewMatrix()
        {
            Vector3 forward = Vector3.Transform(-Vector3.UnitZ, Transform.Rotation);
            Vector3 up = Vector3.Transform(Vector3.UnitY, Transform.Rotation);
            Vector3 target = forward + Transform.Position;

            return Matrix4.LookAt(Transform.Position, target, up);
        }

        public Matrix4 GetProjectionMatrix(float aspectRatio)
        {
            Matrix4 projectionMatrix = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(FieldOfViewDegrees), aspectRatio, NearClip, FarClip);

            return projectionMatrix;
        }
    }
}