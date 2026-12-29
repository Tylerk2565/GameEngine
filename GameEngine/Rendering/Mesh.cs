using OpenTK.Graphics.OpenGL4;

namespace GameEngine.Rendering
{
    public sealed class Mesh : IDisposable
    {
        private int _vertexArrayHandle;
        private int _vertexBufferHandle;
        private readonly int _vertexCount;

        private int _elementBufferHandle;
        private readonly int _indexCount;

        public Mesh(float[] positions, uint[] indices)
        {
            if (positions == null || indices == null || positions.Length == 0)
            {
                throw new ArgumentNullException(nameof(positions) + " or " + nameof(indices));
            }

            _vertexCount = positions.Length / 3;

            if (indices.Length > 0 && indices.Length % 3 != 0)
            {
                throw new ArgumentException("The number of indices must be a multiple of 3.", nameof(indices));
            }

            if (indices.Length > 0 && indices.Length < _vertexCount)
            {
                throw new ArgumentException("The number of indices must be at least equal to the number of vertices.", nameof(indices));
            }

            _vertexArrayHandle = GL.GenVertexArray();
            GL.BindVertexArray(_vertexArrayHandle);

            _vertexBufferHandle = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferHandle);
            GL.BufferData(BufferTarget.ArrayBuffer, positions.Length * sizeof(float), positions, BufferUsageHint.StaticDraw);

            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            _elementBufferHandle = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, _elementBufferHandle);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.StaticDraw);

            _indexCount = indices.Length;
        }

        public void Draw()
        {
            if (_vertexArrayHandle == 0)
            {
                throw new ObjectDisposedException(nameof(Mesh));
            }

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