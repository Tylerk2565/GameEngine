using GameEngine.Rendering;

namespace GameEngine.Scene
{
    public class GameObject(string name, MeshRenderer? renderer = null)
    {
        public string Name { get; } = name;
        public Transform Transform { get; } = new Transform();
        public MeshRenderer? Renderer { get; set; } = renderer;
    }
}