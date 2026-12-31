using OpenTK.Mathematics;

namespace GameEngine.Rendering
{
    public static class MeshFactory
    {
        public static Mesh CreateCube()
        {
            List<Vertex> vertices = new List<Vertex>();
            List<uint> indices = new List<uint>();

            Vector3[] corners =
            {
                new Vector3(-0.5f, -0.5f, -0.5f),
                new Vector3(0.5f, -0.5f, -0.5f),
                new Vector3(0.5f, 0.5f, -0.5f),
                new Vector3(-0.5f, 0.5f, -0.5f),
                new Vector3(-0.5f, -0.5f, 0.5f),
                new Vector3(0.5f, -0.5f, 0.5f),
                new Vector3(0.5f, 0.5f, 0.5f),
                new Vector3(-0.5f, 0.5f, 0.5f)
            };

            // Define the six faces of the cube
            AddFace(vertices, indices, corners[0], corners[1], corners[2], corners[3]); // Front
            AddFace(vertices, indices, corners[4], corners[7], corners[6], corners[5]); // Back
            AddFace(vertices, indices, corners[3], corners[2], corners[6], corners[7]); // Top
            AddFace(vertices, indices, corners[0], corners[4], corners[5], corners[1]); // Bottom
            AddFace(vertices, indices, corners[0], corners[3], corners[7], corners[4]); // Left
            AddFace(vertices, indices, corners[1], corners[5], corners[6], corners[2]); // Right

            return new Mesh(vertices.ToArray(), indices.ToArray());
        }

        private static void AddFace(List<Vertex> vertices, List<uint> indices, Vector3 bottomLeft, Vector3 bottomRight, Vector3 topRight, Vector3 topLeft)
        {
            int start = vertices.Count;

            vertices.Add(new Vertex(bottomLeft, Vector3.One, new Vector2(0f, 0f)));
            vertices.Add(new Vertex(bottomRight, Vector3.One, new Vector2(1f, 0f)));
            vertices.Add(new Vertex(topRight, Vector3.One, new Vector2(1f, 1f)));
            vertices.Add(new Vertex(topLeft, Vector3.One, new Vector2(0f, 1f)));

            indices.AddRange(new uint[] { (uint)start, (uint)start + 1, (uint)start + 2, (uint)start, (uint)start + 2, (uint)start + 3 });
        }
    }
}