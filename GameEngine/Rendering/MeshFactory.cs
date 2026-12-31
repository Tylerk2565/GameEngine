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

            AddFace(vertices, indices, corners[4], corners[5], corners[6], corners[7]); 
            AddFace(vertices, indices, corners[1], corners[0], corners[3], corners[2]); 
            AddFace(vertices, indices, corners[7], corners[6], corners[2], corners[3]); 
            AddFace(vertices, indices, corners[0], corners[1], corners[5], corners[4]); 
            AddFace(vertices, indices, corners[0], corners[4], corners[7], corners[3]); 
            AddFace(vertices, indices, corners[5], corners[1], corners[2], corners[6]); 

            return new Mesh(vertices.ToArray(), indices.ToArray());
        }

        private static void AddFace(List<Vertex> vertices, List<uint> indices, Vector3 bottomLeft, Vector3 bottomRight, Vector3 topRight, Vector3 topLeft)
        {
            uint start = (uint)vertices.Count;

            Vector3 edge1 = bottomRight - bottomLeft;
            Vector3 edge2 = topRight - bottomLeft;
            Vector3 normal = Vector3.Cross(edge1, edge2).Normalized();

            vertices.Add(new Vertex(bottomLeft, Vector3.One, new Vector2(0f, 0f), normal));
            vertices.Add(new Vertex(bottomRight, Vector3.One, new Vector2(1f, 0f), normal));
            vertices.Add(new Vertex(topRight, Vector3.One, new Vector2(1f, 1f), normal));
            vertices.Add(new Vertex(topLeft, Vector3.One, new Vector2(0f, 1f), normal));

            indices.AddRange(new uint[] { start, start + 1, start + 2, start, start + 2, start + 3 });
        }
    }
}