using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// Many slabs in one mesh, so a tower of hundreds of slabs is drawn in one go. The mesh grows when
    /// needed and is reused by every run.
    /// </summary>
    public sealed class SlabMesh : IDisposable
    {
        private const int VerticesPerSlab = 24;
        private const int IndicesPerSlab = 36;
        private const MeshUpdateFlags Quiet = MeshUpdateFlags.DontRecalculateBounds
            | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;

        private readonly VertexAttributeDescriptor[] layout =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
            new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
            new VertexAttributeDescriptor(VertexAttribute.Tangent, VertexAttributeFormat.Float32, 4),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float32, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 3)
        };

        private readonly Vertex[] slabVertices = new Vertex[VerticesPerSlab];
        private Vertex[] vertices = Array.Empty<Vertex>();
        private int capacity;

        public SlabMesh(int startCapacity)
        {
            Mesh = new Mesh { name = "Slabs" };
            Mesh.MarkDynamic();
            Grow(startCapacity);
        }

        public Mesh Mesh { get; }

        /// <summary>Makes a single cube of size 1 for objects that move by themselves.</summary>
        public static SlabMesh UnitCube()
        {
            var cube = new SlabMesh(1);
            cube.Set(0, Vector3.zero, Vector3.one, Color.white);
            cube.ShowRange(0, 1);
            cube.Mesh.bounds = new Bounds(Vector3.zero, Vector3.one);
            return cube;
        }

        public void Set(int index, Vector3 center, Vector3 size, Color color)
        {
            if (index >= capacity)
            {
                Grow(capacity * 2);
            }

            Color linear = color.linear;
            int next = 0;
            for (int axis = 0; axis < 3; axis++)
            {
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    Vector3 normal = Vector3.zero;
                    normal[axis] = sign;
                    Vector3 tangent = Vector3.zero;
                    tangent[(axis + 1) % 3] = 1f;
                    Vector3 bitangent = Vector3.Cross(normal, tangent);
                    for (int corner = 0; corner < 4; corner++)
                    {
                        float u = corner == 1 || corner == 2 ? 1f : 0f;
                        float v = corner >= 2 ? 1f : 0f;
                        Vector3 place = (normal + tangent * (u * 2f - 1f) + bitangent * (v * 2f - 1f)) / 2f;
                        slabVertices[next++] = new Vertex
                        {
                            Position = center + Vector3.Scale(place, size),
                            Normal = normal,
                            Tangent = new Vector4(tangent.x, tangent.y, tangent.z, 1f),
                            Color = linear,
                            FaceAndLevel = new Vector3(u, v, index)
                        };
                    }
                }
            }

            int start = index * VerticesPerSlab;
            Array.Copy(slabVertices, 0, vertices, start, VerticesPerSlab);
            Mesh.SetVertexBufferData(slabVertices, 0, start, VerticesPerSlab, 0, Quiet);
        }

        /// <summary>Draws only these slabs. The rest stay ready but cost nothing.</summary>
        public void ShowRange(int first, int count) => Mesh.SetSubMesh(0,
            new SubMeshDescriptor(first * IndicesPerSlab, count * IndicesPerSlab), Quiet);

        public void Dispose() => UnityEngine.Object.Destroy(Mesh);

        private void Grow(int newCapacity)
        {
            capacity = newCapacity;
            Array.Resize(ref vertices, capacity * VerticesPerSlab);
            var indices = new int[capacity * IndicesPerSlab];
            for (int face = 0; face < capacity * 6; face++)
            {
                int corner = face * 4;
                int at = face * 6;
                indices[at] = corner;
                indices[at + 1] = corner + 1;
                indices[at + 2] = corner + 2;
                indices[at + 3] = corner;
                indices[at + 4] = corner + 2;
                indices[at + 5] = corner + 3;
            }

            Mesh.SetVertexBufferParams(vertices.Length, layout);
            Mesh.SetVertexBufferData(vertices, 0, 0, vertices.Length, 0, Quiet);
            Mesh.SetIndexBufferParams(indices.Length, IndexFormat.UInt32);
            Mesh.SetIndexBufferData(indices, 0, 0, indices.Length, Quiet);
            Mesh.subMeshCount = 1;
            Mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100000f);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Vertex
        {
            public Vector3 Position;
            public Vector3 Normal;
            public Vector4 Tangent;
            public Color Color;
            public Vector3 FaceAndLevel;
        }
    }
}
