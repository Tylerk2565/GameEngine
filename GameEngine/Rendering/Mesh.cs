using OpenTK.Graphics.OpenGL4;
using System.Runtime.InteropServices;

namespace GameEngine.Rendering
{
    public sealed class Mesh : IDisposable
    {
        private const int IndicesPerTriangle = 3;

        private int _vertexArrayHandle;
        private int _vertexBufferHandle;
        private readonly int _vertexCount;

        private int _elementBufferHandle;
        private readonly int _indexCount;

        public Mesh(Vertex[] vertices, uint[] indices)
        {
            ArgumentNullException.ThrowIfNull(vertices, nameof(vertices));
            ArgumentNullException.ThrowIfNull(indices, nameof(indices));

            if (vertices.Length == 0)
                throw new ArgumentException("Vertices array cannot be empty.", nameof(vertices));

            _vertexCount = vertices.Length;

            if (indices.Length == 0)
                throw new ArgumentException("Indices array cannot be empty.", nameof(indices));

            if (indices.Length % IndicesPerTriangle != 0)
                throw new ArgumentException("Each triangle must contain three indices.", nameof(indices));
            
            foreach (uint index in indices)
            {
                if (index >= (uint)_vertexCount)
                {
                    throw new ArgumentException($"Index {index} exceeds the vertex range.", nameof(indices));
                }
            }

            int stride = Marshal.SizeOf<Vertex>();
            int colorOffset = Marshal.OffsetOf<Vertex>(nameof(Vertex.Color)).ToInt32();
            int textureCoordOffset = Marshal.OffsetOf<Vertex>(nameof(Vertex.TextureCoord)).ToInt32();
            int normalOffset = Marshal.OffsetOf<Vertex>(nameof(Vertex.Normal)).ToInt32();

            _vertexArrayHandle = GL.GenVertexArray();
            GL.BindVertexArray(_vertexArrayHandle);

            _vertexBufferHandle = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferHandle);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * stride, vertices, BufferUsageHint.StaticDraw);

            // Position Attribute
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, stride, 0);
            GL.EnableVertexAttribArray(0);

            // Color Attribute
            GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, colorOffset);
            GL.EnableVertexAttribArray(1);

            // Texture Coordinate Attribute
            GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, stride, textureCoordOffset);
            GL.EnableVertexAttribArray(2);

            // Normal Attribute
            GL.VertexAttribPointer(3, 3, VertexAttribPointerType.Float, false, stride, normalOffset);
            GL.EnableVertexAttribArray(3);

            _elementBufferHandle = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, _elementBufferHandle);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.StaticDraw);

            _indexCount = indices.Length;
        }

        public void Draw()
        {
            if (_vertexArrayHandle == 0)
                throw new ObjectDisposedException(nameof(Mesh));
            
            GL.BindVertexArray(_vertexArrayHandle);
            GL.DrawElements(PrimitiveType.Triangles, _indexCount, DrawElementsType.UnsignedInt, 0);
        }

        public void Dispose()
        {
            if (_vertexArrayHandle == 0) return;

            GL.DeleteVertexArray(_vertexArrayHandle);
            GL.DeleteBuffer(_vertexBufferHandle);
            GL.DeleteBuffer(_elementBufferHandle);

            _vertexArrayHandle = 0;
            _vertexBufferHandle = 0;
            _elementBufferHandle = 0;
        }
    }
}