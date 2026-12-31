namespace GameEngine.Rendering
{
    public sealed class MeshRenderer(Mesh mesh, Material material)
    {
        public Mesh Mesh { get; } = mesh;
        public Material Material { get; } = material;
    }
}