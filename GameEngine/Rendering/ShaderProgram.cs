using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System.Runtime.InteropServices.Marshalling;

namespace GameEngine.Rendering
{
    public sealed class ShaderProgram : IDisposable
    {
        private int _handle;

        public ShaderProgram(string vertexShaderSource, string fragmentShaderSource)
        {
            int vertexShaderHandle = 0;
            int fragmentShaderHandle = 0;

            try
            {
                vertexShaderHandle = CompileShader(ShaderType.VertexShader, vertexShaderSource);
                fragmentShaderHandle = CompileShader(ShaderType.FragmentShader, fragmentShaderSource);

                _handle = LinkShaderProgram(vertexShaderHandle, fragmentShaderHandle);

                GL.DetachShader(_handle, vertexShaderHandle);
                GL.DetachShader(_handle, fragmentShaderHandle);
            }
            finally
            {
                if (vertexShaderHandle != 0) 
                    GL.DeleteShader(vertexShaderHandle); 
                
                if (fragmentShaderHandle != 0) 
                    GL.DeleteShader(fragmentShaderHandle);
            }  
        }

        public void Use()
        {
            if (_handle == 0)
                throw new ObjectDisposedException(nameof(ShaderProgram));
            
            GL.UseProgram(_handle);
        }

        public void Dispose()
        {
            if (_handle == 0) return;

            GL.DeleteProgram(_handle);
            _handle = 0;
        }

        public void SetMatrix4(string name, Matrix4 matrix)
        {
            if (_handle == 0)
                throw new ObjectDisposedException(nameof(ShaderProgram));           
                
            int location = GL.GetUniformLocation(_handle, name);

            if (location == -1)
                throw new ArgumentException($"Uniform '{name}' was not found.", nameof(name));
          
            GL.UniformMatrix4(location, true, ref matrix);
        }

        public void SetInt(string name, int value)
        {
            if (_handle == 0)
                throw new ObjectDisposedException(nameof(ShaderProgram));

            int location = GL.GetUniformLocation(_handle, name);

            if (location == -1)
                throw new ArgumentException($"Uniform '{name}' was not found.", nameof(name));

            GL.Uniform1(location, value);
        }

        public void SetVector3(string name, Vector3 value)
        {
            if (_handle == 0)
                throw new ObjectDisposedException(nameof(ShaderProgram));

            int location = GL.GetUniformLocation(_handle, name);

            if (location == -1)
                throw new ArgumentException($"Uniform '{name}' was not found.", nameof(name));

            GL.Uniform3(location, value.X, value.Y, value.Z);   
        }

        private static int CompileShader(ShaderType type, string source)
        {
            int shaderHandle = GL.CreateShader(type);

            GL.ShaderSource(shaderHandle, source);
            GL.CompileShader(shaderHandle);

            GL.GetShader(shaderHandle, ShaderParameter.CompileStatus, out int success);

            if (success == 0)
            {
                string infoLog = GL.GetShaderInfoLog(shaderHandle);
                GL.DeleteShader(shaderHandle);

                throw new InvalidOperationException($"Failed to compile {type}: {infoLog}");
            }

            return shaderHandle;
        }

        private static int LinkShaderProgram(int vertexShaderHandle, int fragmentShaderHandle)
        {
            int shaderProgramHandle = GL.CreateProgram();

            GL.AttachShader(shaderProgramHandle, vertexShaderHandle);
            GL.AttachShader(shaderProgramHandle, fragmentShaderHandle);

            GL.LinkProgram(shaderProgramHandle);

            GL.GetProgram(shaderProgramHandle, GetProgramParameterName.LinkStatus, out int success);

            if (success == 0)
            {
                string infoLog = GL.GetProgramInfoLog(shaderProgramHandle);
                GL.DeleteProgram(shaderProgramHandle);

                throw new InvalidOperationException($"Failed to link shader program: {infoLog}");
            }

            return shaderProgramHandle;
        }
    }
}