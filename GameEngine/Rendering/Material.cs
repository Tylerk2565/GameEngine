using OpenTK.Graphics.OpenGL4;

namespace GameEngine.Rendering
{
    public sealed class Material(ShaderProgram shader, Texture2D texture)
    {
        public ShaderProgram Shader { get; } = shader ?? throw new ArgumentNullException(nameof(shader));
        public Texture2D Texture { get; } = texture ?? throw new ArgumentNullException(nameof(texture));

        public void Bind()
        {
            Shader.Use();
            Texture.Bind(TextureUnit.Texture0);
            Shader.SetInt("uTexture", 0);
        }
    }
}