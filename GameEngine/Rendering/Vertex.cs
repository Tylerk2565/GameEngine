using OpenTK.Mathematics;
using System.Runtime.InteropServices;

namespace GameEngine.Rendering
{ 
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Vertex(Vector3 position, Vector3 color)
    {
        public readonly Vector3 Position = position;
        public readonly Vector3 Color = color;
    }
}