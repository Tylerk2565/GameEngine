namespace GameEngine.Scene
{
    public abstract class Component
    {
        private GameObject? _gameObject;
        public GameObject GameObject => _gameObject ?? throw new InvalidOperationException("Component is not attached to a GameObject.");

        internal void Attach(GameObject gameObject)
        {
            ArgumentNullException.ThrowIfNull(gameObject, nameof(gameObject));

            if (_gameObject is not null)
                throw new InvalidOperationException("Component is already attached to a GameObject.");

            _gameObject = gameObject;
        }

        public virtual void Update(float deltaTime)
        {
        }
    }
}