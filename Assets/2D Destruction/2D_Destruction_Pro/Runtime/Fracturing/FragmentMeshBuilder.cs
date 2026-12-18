using System;
using UnityEngine;

namespace ERAGANX.DestructionPro
{
    /// <summary>Single mesh/collider construction path for grid, manual and runtime geometry.</summary>
    public static class FragmentMeshBuilder
    {
        public static Mesh Build(FragmentData data)
        {
            if (!data.TryValidate(out string error)) throw new ArgumentException(error);
            int count = data.Vertices.Count;
            var positions = new Vector3[count];
            var uv = new Vector2[count];
            var colors = new Color[count];
            var normals = new Vector3[count];
            var tangents = new Vector4[count];
            var triangles = new int[data.Triangles.Count];
            for (int i = 0; i < count; i++)
            {
                positions[i] = data.Vertices[i] - data.Pivot; uv[i] = data.UV[i];
                colors[i] = Color.white; normals[i] = Vector3.back; tangents[i] = new Vector4(1, 0, 0, 1);
            }
            for (int i = 0; i < triangles.Length; i++) triangles[i] = data.Triangles[i];
            var mesh = new Mesh { name = data.DisplayName, hideFlags = HideFlags.DontSave };
            mesh.vertices = positions; mesh.uv = uv; mesh.colors = colors; mesh.normals = normals;
            mesh.tangents = tangents; mesh.triangles = triangles; mesh.RecalculateBounds();
            return mesh;
        }

        public static Vector2[] ColliderPath(FragmentData data)
        {
            if (data.PartCount != 1) throw new ArgumentException("Compound fragments require ColliderPaths.");
            var points = new Vector2[data.Vertices.Count];
            for (int i = 0; i < points.Length; i++) points[i] = data.Vertices[i] - data.Pivot;
            return points;
        }

        public static Vector2[][] ColliderPaths(FragmentData data)
        {
            var paths = new Vector2[data.PartCount][];
            for (int i = 0; i < paths.Length; i++)
            {
                paths[i] = data.GetPart(i);
                for (int j = 0; j < paths[i].Length; j++) paths[i][j] -= data.Pivot;
            }
            return paths;
        }
    }
}
