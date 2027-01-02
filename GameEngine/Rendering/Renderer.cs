using GameEngine.Scene;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace GameEngine.Rendering
{
    public sealed class Renderer
    {
        public void Render(Scene.Scene scene, float aspectRatio)
        {
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            Matrix4 viewMatrix = scene.Camera.GetViewMatrix();
            Matrix4 projectionMatrix = scene.Camera.GetProjectionMatrix(aspectRatio);

            foreach (GameObject obj in scene.GameObjects)
            {
                MeshRenderer? renderer = obj.GetComponent<MeshRenderer>();

                if (renderer is null) continue;

                Material material = renderer.Material;
                Mesh mesh = renderer.Mesh;

                Matrix4 modelMatrix = obj.Transform.GetModelMatrix();

                material.Bind();

                ShaderProgram shader = material.Shader;

                shader.SetMatrix4("uModel", modelMatrix);
                shader.SetMatrix4("uView", viewMatrix);
                shader.SetMatrix4("uProjection", projectionMatrix);
                shader.SetVector3("uLightDirection", scene.LightDirection);

                mesh.Draw();
            }
        }
    }
}