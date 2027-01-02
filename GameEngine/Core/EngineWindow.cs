using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Graphics.OpenGL4;
using GameEngine.Rendering;
using OpenTK.Mathematics;
using GameEngine.Scene;
using GameEngine.Scene.Components;
using GameEngine.Input;

namespace GameEngine.Core
{
    public class EngineWindow(int width, int height, string title) : GameWindow(GameWindowSettings.Default, new NativeWindowSettings()
    {
        ClientSize = (width, height),
        Title = title
    })
    {
        private readonly Renderer _renderer = new Renderer();
        private readonly Scene.Scene _scene = new();
        private readonly InputState _input = new();
       
        private ShaderProgram? _shaderProgram;
        private Mesh? _mesh;
        private Texture2D? _texture;
        private Material? _material;

        protected override void OnLoad()
        {
            base.OnLoad();

            GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);
            GL.Enable(EnableCap.DepthTest);

            _scene.Camera.Transform.Position = new Vector3(0f, 0f, 5f);
            _scene.LightDirection = new Vector3(-0.5f, -1f, -0.3f);

            string vertexSource = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "Shaders", "Shader.vert"));
            string fragmentSource = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "Shaders", "Shader.frag"));

            _mesh = MeshFactory.CreateCube();
            _shaderProgram = new ShaderProgram(vertexSource, fragmentSource);
            _texture = new Texture2D(Path.Combine(AppContext.BaseDirectory, "Assets", "Textures", "Texture.png"));
            _material = new Material(_shaderProgram, _texture);

            GameObject cube1 = new GameObject("Cube A");
            GameObject cube2 = new GameObject("Cube B");

            cube1.Transform.Position = new Vector3(-1.2f, 0f, 0f);
            cube2.Transform.Position = new Vector3(1.2f, 0f, 0f);

            cube1.AddComponent(new MeshRenderer(_mesh, _material));
            cube1.AddComponent(new Rotator(Vector3.UnitY, 90f));
            cube2.AddComponent(new MeshRenderer(_mesh, _material));
            cube2.AddComponent(new Rotator(Vector3.UnitX, 45f));

            _scene.AddGameObject(cube1);
            _scene.AddGameObject(cube2);

            Console.WriteLine("Engine Initialized");
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            _input.Update(KeyboardState);

            float deltaTime = (float)e.Time;

            _scene.Update(deltaTime);

            if (_input.IsKeyDown(Keys.Escape))
            {
                Close();
                return;
            }
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            if (FramebufferSize.X == 0 || FramebufferSize.Y == 0) return;

            float aspectRatio = FramebufferSize.X / (float)FramebufferSize.Y;

            _renderer.Render(_scene, aspectRatio);

            SwapBuffers();
        }

        protected override void OnUnload()
        {
            base.OnUnload();

            _mesh?.Dispose();
            _shaderProgram?.Dispose();
            _texture?.Dispose();

            Console.WriteLine("Engine Unloaded");
        }

        protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
        {
            base.OnFramebufferResize(e);

            GL.Viewport(0, 0, e.Width, e.Height);
        }
    }
}
