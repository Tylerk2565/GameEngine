using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Graphics.OpenGL4;
using GameEngine.Rendering;

namespace GameEngine.Core
{
    public class EngineWindow(int width, int height, string title) : GameWindow(GameWindowSettings.Default, new NativeWindowSettings()
    {
        ClientSize = (width, height),
        Title = title
    })
    {
        private readonly float[] _vertices =
        {
            -0.5f, -0.5f, 0.0f,
             0.5f, -0.5f, 0.0f,
             0.5f,  0.5f, 0.0f,
            -0.5f,  0.5f, 0.0f
        };

        private readonly uint[] _indices =
        {
            0, 1, 2,
            0, 2, 3
        };

        private ShaderProgram? _shaderProgram;
        private Mesh? _mesh;
     
        protected override void OnLoad()
        {
            base.OnLoad();

            string vertexSource = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "Shaders", "Shader.vert"));
            string fragmentSource = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "Shaders", "Shader.frag"));

            GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);

            _mesh = new Mesh(_vertices, _indices);

            _shaderProgram = new ShaderProgram(vertexSource, fragmentSource);

            Console.WriteLine("Engine Initialized");
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            float deltaTime = (float)e.Time;

            if (KeyboardState.IsKeyDown(Keys.Escape))
            {
                Close();
            }
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            GL.Clear(ClearBufferMask.ColorBufferBit);

            if (_shaderProgram is null)
            {
                throw new InvalidOperationException("Shader program is not initialized");
            }

            if (_mesh is null)
            {
                throw new InvalidOperationException("Mesh is not initialized");
            }

            _shaderProgram.Use();
            _mesh.Draw();

            SwapBuffers();
        }

        protected override void OnUnload()
        {
            base.OnUnload();

            _mesh?.Dispose();
            _shaderProgram?.Dispose();

            Console.WriteLine("Engine Unloaded");
        }

        protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
        {
            base.OnFramebufferResize(e);

            GL.Viewport(0, 0, e.Width, e.Height);
        }
    }
}
