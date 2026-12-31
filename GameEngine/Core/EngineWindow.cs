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
        private static readonly Vector3 RotationAxis = Vector3.Normalize(new Vector3(1f, 1f, 0f));
        private float _rotationRadians;

        private readonly Vertex[] _vertices =
        {
            new(new Vector3(-0.5f, -0.5f, 0.5f), new Vector3(1f, 0f, 0f), new Vector2(0f, 0f)),
            new(new Vector3( 0.5f, -0.5f, 0.5f), new Vector3(0f, 1f, 0f), new Vector2(1f, 0f)),
            new(new Vector3( 0.5f,  0.5f, 0.5f), new Vector3(0f, 0f, 1f), new Vector2(1f, 1f)),
            new(new Vector3(-0.5f,  0.5f, 0.5f), new Vector3(1f, 0f, 1f), new Vector2(0f, 1f)),

            new(new Vector3(-0.5f, -0.5f, -0.5f), new Vector3(1f, 0f, 0f), new Vector2(0f, 0f)),
            new(new Vector3( 0.5f, -0.5f, -0.5f), new Vector3(0f, 1f, 0f), new Vector2(1f, 0f)),
            new(new Vector3( 0.5f,  0.5f, -0.5f), new Vector3(0f, 0f, 1f), new Vector2(1f, 1f)),
            new(new Vector3(-0.5f,  0.5f, -0.5f), new Vector3(1f, 0f, 1f), new Vector2(0f, 1f)),
        };

        private readonly uint[] _indices =
        {
            // Front (+Z)
            0, 1, 2,
            0, 2, 3,

            // Back (-Z)
            4, 7, 6,
            4, 6, 5,

            // Left (-X)
            4, 0, 3,
            4, 3, 7,

            // Right (+X)
            1, 5, 6,
            1, 6, 2,

            // Top (+Y)
            3, 2, 6,
            3, 6, 7,

            // Bottom (-Y)
            4, 5, 1,
            4, 1, 0
        };

        private ShaderProgram? _shaderProgram;
        private Mesh? _mesh;
        private readonly Transform _transform = new Transform();
        private readonly Camera _camera = new Camera();
        private Texture2D? _texture;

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
            Console.WriteLine("Engine Initialized");
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            float deltaTime = (float)e.Time;

            _rotationRadians += MathHelper.DegreesToRadians(RotationSpeed) * deltaTime;
            _transform.Rotation = Quaternion.FromAxisAngle(RotationAxis, _rotationRadians);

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

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            float aspectRatio = FramebufferSize.X / (float)FramebufferSize.Y;

            Matrix4 modelMatrix = _transform.GetModelMatrix();
            Matrix4 viewMatrix = _camera.GetViewMatrix();
            Matrix4 projectionMatrix = _camera.GetProjectionMatrix(aspectRatio);

            _shaderProgram.Use();
            _shaderProgram.SetMatrix4("uModel", modelMatrix);
            _shaderProgram.SetMatrix4("uView", viewMatrix);
            _shaderProgram.SetMatrix4("uProjection", projectionMatrix);
            _texture.Bind(TextureUnit.Texture0);
            _shaderProgram.SetInt("uTexture", 0);
            _mesh.Draw();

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
