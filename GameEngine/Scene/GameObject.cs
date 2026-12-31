using GameEngine.Rendering;

namespace GameEngine.Scene
{
    public class GameObject(string name, MeshRenderer? renderer = null)
    {
        private readonly List<Component> _components = new List<Component>();

        public string Name { get; } = name;
        public Transform Transform { get; } = new Transform();
        public MeshRenderer? Renderer { get; set; } = renderer;

        internal void Update(float deltaTime)
        {
            foreach (var component in _components)
            {
                component.Update(deltaTime);
            }
        }

        public void AddComponent(Component component)
        {
            if (component == null)
                throw new ArgumentException("Component cannot be null.", nameof(component));

            component.Attach(this);
            _components.Add(component);
        }
    }
}