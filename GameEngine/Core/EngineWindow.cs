using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Graphics.OpenGL4;
using GameEngine.Rendering;
using OpenTK.Mathematics;
using GameEngine.Scene;

namespace GameEngine.Core
{
    public class EngineWindow(int width, int height, string title) : GameWindow(GameWindowSettings.Default, new NativeWindowSettings()
    {
        ClientSize = (width, height),
        Title = title
    })
    {
        private const float RotationSpeed = 90f;
        private static readonly Vector3 LightDirection = new Vector3(-0.5f, -1f, -0.3f);

        private static readonly Vector3 RotationAxis = Vector3.Normalize(new Vector3(1f, 1f, 0f));
        private float _rotationRadians;

        private readonly List<GameObject> _gameObjects = new List<GameObject>();
        private readonly Camera _camera = new Camera();
        private readonly Renderer _renderer = new Renderer();
       
        private ShaderProgram? _shaderProgram;
        private Mesh? _mesh;
        private Texture2D? _texture;
        private Material? _material;

        protected override void OnLoad()
        {
            base.OnLoad();

            GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);
            GL.Enable(EnableCap.DepthTest);

            _camera.Transform.Position = new Vector3(0f, 0f, 5f);

            string vertexSource = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "Shaders", "Shader.vert"));
            string fragmentSource = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "Shaders", "Shader.frag"));

            _mesh = MeshFactory.CreateCube();
            _shaderProgram = new ShaderProgram(vertexSource, fragmentSource);
            _texture = new Texture2D(Path.Combine(AppContext.BaseDirectory, "Assets", "Textures", "Texture.png"));
            _material = new Material(_shaderProgram, _texture);

            GameObject cube1 = new GameObject("Cube A", new MeshRenderer(_mesh, _material));
            GameObject cube2 = new GameObject("Cube B", new MeshRenderer(_mesh, _material));

            cube1.Transform.Position = new Vector3(-1.2f, 0f, 0f);
            cube2.Transform.Position = new Vector3(1.2f, 0f, 0f);

            _gameObjects.Add(cube1);
            _gameObjects.Add(cube2);

            Console.WriteLine("Engine Initialized");
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            float deltaTime = (float)e.Time;

            foreach (GameObject obj in _gameObjects)
            {
                obj.Transform.Rotation = Quaternion.FromAxisAngle(RotationAxis, _rotationRadians);
            }

            _rotationRadians += MathHelper.DegreesToRadians(RotationSpeed) * deltaTime;

            if (KeyboardState.IsKeyDown(Keys.Escape))
            {
                Close();
            }
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            if (FramebufferSize.X == 0 || FramebufferSize.Y == 0) return;

            if (_shaderProgram is null)
                throw new InvalidOperationException("Shader program is not initialized");
           
            if (_mesh is null)
                throw new InvalidOperationException("Mesh is not initialized");

            if (_texture is null)
                throw new InvalidOperationException("Texture is not initialized");

            if (_material is null)
                throw new InvalidOperationException("Material is not initialized");

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            float aspectRatio = FramebufferSize.X / (float)FramebufferSize.Y;

            Matrix4 viewMatrix = _camera.GetViewMatrix();
            Matrix4 projectionMatrix = _camera.GetProjectionMatrix(aspectRatio);

            foreach (GameObject obj in _gameObjects)
            {
                MeshRenderer? renderer = obj.Renderer;

                if (renderer is null) continue;

                Material material = renderer.Material;
                Mesh mesh = renderer.Mesh;

                Matrix4 modelMatrix = obj.Transform.GetModelMatrix();
                
                material.Bind();

                ShaderProgram shader = material.Shader;

                shader.SetMatrix4("uModel", modelMatrix);
                shader.SetMatrix4("uView", viewMatrix);
                shader.SetMatrix4("uProjection", projectionMatrix);
                shader.SetVector3("uLightDirection", LightDirection);

                mesh.Draw();
            }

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
