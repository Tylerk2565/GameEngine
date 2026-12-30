using OpenTK.Mathematics;

namespace GameEngine.Scene
{
    public class Transform
    {
        public Vector3 Position { get; set; } = Vector3.Zero;
        public Quaternion Rotation { get; set; } = Quaternion.Identity;
        public Vector3 Scale { get; set; } = Vector3.One;

        public Matrix4 GetModelMatrix()
        {
            Matrix4 scale = Matrix4.CreateScale(Scale);
            Matrix4 rotationMatrix = Matrix4.CreateFromQuaternion(Rotation);
            Matrix4 translation = Matrix4.CreateTranslation(Position);

            return scale * rotationMatrix * translation;
        }
    }
}
   