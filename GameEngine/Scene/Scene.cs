using OpenTK.Mathematics;

namespace GameEngine.Scene
{
    public class Scene
    {
        private readonly List<GameObject> _gameObjects = new List<GameObject>();
        public IReadOnlyList<GameObject> GameObjects => _gameObjects;
        public Camera Camera { get; } = new();
        public Vector3 LightDirection { get; set; }

        public void AddGameObject(GameObject gameObject)
        {
            ArgumentNullException.ThrowIfNull(gameObject);

            if (_gameObjects.Contains(gameObject))
                throw new ArgumentException("Game object is already in the scene.", nameof(gameObject));

            _gameObjects.Add(gameObject);
        }

        public bool RemoveGameObject(GameObject gameObject)
        {
            return _gameObjects.Remove(gameObject);
        }

        public void Update(float deltaTime)
        {
            foreach (var gameObject in _gameObjects)
            {
                gameObject.Update(deltaTime);
            }
        }
    }
}