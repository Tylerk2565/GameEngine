using GameEngine.Scene;

namespace GameEngine.Rendering
{
    public sealed class MeshRenderer(Mesh mesh, Material material) : Component
    {
        public Mesh Mesh { get; } = mesh ?? throw new ArgumentNullException(nameof(mesh));
        public Material Material { get; } = material ?? throw new ArgumentNullException(nameof(material));
    }
}