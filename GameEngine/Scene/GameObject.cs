using GameEngine.Rendering;

namespace GameEngine.Scene
{
    public class GameObject(string name)
    {
        private readonly List<Component> _components = new List<Component>();

        public string Name { get; } = name;
        public Transform Transform { get; } = new Transform();

        internal void Update(float deltaTime)
        {
            foreach (var component in _components)
            {
                component.Update(deltaTime);
            }
        }

        public void AddComponent(Component component)
        {
            ArgumentNullException.ThrowIfNull(component);

            component.Attach(this);
            _components.Add(component);
        }

        public T? GetComponent<T>() where T : Component
        {
            foreach (var component in _components)
            {
                if (component is T matchingComponent)
                    return matchingComponent;
            }

            return null;
        }
    }
}