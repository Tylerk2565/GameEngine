using OpenTK.Graphics.OpenGL4;
using StbImageSharp;

namespace GameEngine.Rendering
{
    public sealed class Texture2D : IDisposable
    {
        private int _handle;

        public int Width { get; }
        public int Height { get; }

        public Texture2D(string path)
        {
            StbImage.stbi_set_flip_vertically_on_load(1);

            using var stream = File.OpenRead(path);

            ImageResult image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);

            Width = image.Width;
            Height = image.Height;

            _handle = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, _handle);
            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba8, Width, Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.NearestMipmapNearest);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);
            GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);
        }

        public void Bind(TextureUnit unit)
        {
            if (_handle == 0)
                throw new ObjectDisposedException(nameof(Texture2D));

            GL.ActiveTexture(unit);
            GL.BindTexture(TextureTarget.Texture2D, _handle);
        }

        public void Dispose()
        {
            if (_handle == 0) return;

            GL.DeleteTexture(_handle);
            _handle = 0;
        }
    }
}