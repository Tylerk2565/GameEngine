using OpenTK.Windowing.GraphicsLibraryFramework;

namespace GameEngine.Input
{
    public sealed class InputState
    {
        private KeyboardState? _keyboardState;

        public void Update(KeyboardState? keyboardState)
        {
            _keyboardState = keyboardState;
        }

        public bool IsKeyDown(Keys key)
        {
            return _keyboardState?.IsKeyDown(key) ?? false;
        }
    }
}