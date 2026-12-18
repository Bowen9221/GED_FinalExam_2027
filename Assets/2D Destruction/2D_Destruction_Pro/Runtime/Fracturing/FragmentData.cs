using System;
using System.Collections.Generic;
using UnityEngine;

namespace ERAGANX.DestructionPro
{
    /// <summary>Serializable source-local geometry used by every fracture source.</summary>
    [Serializable]
    public sealed class FragmentData
    {
        [SerializeField] private string id, displayName, parentId;
        [SerializeField] private int depth;
        [SerializeField] private Sprite sourceSprite;
        [SerializeField] private Vector2[] vertices, uv;
        [SerializeField] private Vector2 pivot;
        [SerializeField] private Rect bounds;
        [SerializeField] private float area;
        [SerializeField] private int[] partSizes;
        [SerializeField] private int[] triangles;
        public string Id => id;
        public string ParentId => parentId;
        public string DisplayName { get => displayName; set => displayName = string.IsNullOrWhiteSpace(value) ? id : value; }
        public int Depth => depth;
        public Sprite SourceSprite => sourceSprite;
        public IReadOnlyList<Vector2> Vertices => vertices;
        public IReadOnlyList<Vector2> UV => uv;
        public Vector2 Pivot => pivot;
        public Rect Bounds => bounds;
        public float Area => area;
        public IReadOnlyList<int> Triangles => triangles;
        public int PartCount => partSizes == null ? 1 : partSizes.Length;

        public Vector2[] GetPart(int index)
        {
            if (index < 0 || index >= PartCount) throw new ArgumentOutOfRangeException(nameof(index));
            int offset = 0;
            for (int i = 0; i < index; i++) offset += partSizes[i];
            int count = partSizes == null ? vertices.Length : partSizes[index];
            var result = new Vector2[count];
            Array.Copy(vertices, offset, result, 0, count);
            return result;
        }

        public bool Contains(Vector2 point)
        {
            for (int i = 0; i < PartCount; i++) if (PolygonGeometry.Contains(GetPart(i), point)) return true;
            return false;
        }

        public static FragmentData Create(Sprite sprite, string id, IReadOnlyList<Vector2> points, int depth = 0, string parentId = null)
            => CreateParts(sprite, id, new[] { PolygonGeometry.Normalize(points) }, depth, parentId);

        /// <summary>Creates one logical fragment from disjoint convex pieces, preserving holes and concave regions.</summary>
        public static FragmentData CreateParts(Sprite sprite, string id, IReadOnlyList<Vector2[]> parts, int depth = 0, string parentId = null)
        {
            if (sprite == null) throw new ArgumentNullException(nameof(sprite));
            if (parts == null || parts.Count == 0 || parts.Count > 4096) throw new ArgumentException("Fragment requires 1–4096 convex parts.");
            var positions = new List<Vector2>();
            var indices = new List<int>();
            var sizes = new int[parts.Count];
            float totalArea = 0; Vector2 weightedCenter = Vector2.zero;
            for (int p = 0; p < parts.Count; p++)
            {
                var polygonPart = PolygonGeometry.Normalize(parts[p]);
                sizes[p] = polygonPart.Length;
                int offset = positions.Count;
                positions.AddRange(polygonPart);
                if (positions.Count > 65535) throw new ArgumentException("Fragment exceeds 65535 vertices.");
                for (int i = 1; i < polygonPart.Length - 1; i++) { indices.Add(offset); indices.Add(offset + i + 1); indices.Add(offset + i); }
                float partArea = PolygonGeometry.Area(polygonPart);
                totalArea += partArea; weightedCenter += PolygonGeometry.Centroid(polygonPart) * partArea;
            }
            var polygon = positions.ToArray();
            var mapping = new SpriteUvMapping(sprite);
            var data = new FragmentData { sourceSprite = sprite, id = id, displayName = id, depth = depth,
                parentId = parentId, vertices = polygon, area = totalArea, partSizes = sizes, triangles = indices.ToArray(),
                pivot = weightedCenter / totalArea, bounds = PolygonGeometry.Bounds(polygon), uv = new Vector2[polygon.Length] };
            for (int i = 0; i < polygon.Length; i++) data.uv[i] = mapping.Map(polygon[i]);
            return data;
        }

        public bool TryValidate(out string error)
        {
            try
            {
                if (sourceSprite == null || string.IsNullOrEmpty(id) || vertices == null || uv == null || vertices.Length != uv.Length)
                    throw new ArgumentException("Fragment needs a source sprite, ID, geometry and matching UVs.");
                if (vertices.Length > 65535 || triangles == null || triangles.Length % 3 != 0 || !ImpactData.Finite(area) || area <= 0)
                    throw new ArgumentException("Fragment triangle/area data is invalid.");
                for (int i = 0; i < PartCount; i++) PolygonGeometry.Normalize(GetPart(i));
                foreach (int index in triangles) if (index < 0 || index >= vertices.Length) throw new ArgumentException("Triangle index is outside the fragment.");
                error = null; return true;
            }
            catch (ArgumentException exception) { error = exception.Message; return false; }
        }
    }

    /// <summary>Affine source-local to atlas UV mapping, including rotated atlas rectangles.</summary>
    public readonly struct SpriteUvMapping
    {
        private readonly Vector2 origin, edge1, edge2, uvOrigin, uv1, uv2;
        private readonly float determinant;
        public SpriteUvMapping(Sprite sprite)
        {
            Vector2[] positions = sprite.vertices, coords = sprite.uv;
            ushort[] triangles = sprite.triangles;
            if (triangles.Length < 3) throw new ArgumentException("Sprite contains no triangles.");
            int a = triangles[0], b = triangles[1], c = triangles[2];
            origin = positions[a]; edge1 = positions[b] - origin; edge2 = positions[c] - origin;
            uvOrigin = coords[a]; uv1 = coords[b] - uvOrigin; uv2 = coords[c] - uvOrigin;
            determinant = edge1.x * edge2.y - edge1.y * edge2.x;
            if (Mathf.Abs(determinant) < 1e-12f) throw new ArgumentException("Sprite has degenerate UV geometry.");
        }
        public Vector2 Map(Vector2 point)
        {
            Vector2 d = point - origin;
            return uvOrigin + uv1 * ((d.x * edge2.y - d.y * edge2.x) / determinant) +
                uv2 * ((edge1.x * d.y - edge1.y * d.x) / determinant);
        }
    }

    public interface IFractureSource
    {
        FragmentData[] Generate(Sprite sprite);
    }

    public sealed class GridFractureSource : IFractureSource
    {
        private readonly int columns, rows, seed;
        private readonly float jitter;
        public GridFractureSource(int columns, int rows, float jitter, int seed)
        { this.columns = columns; this.rows = rows; this.jitter = jitter; this.seed = seed; }
        public FragmentData[] Generate(Sprite sprite)
        {
            Bounds bounds = sprite.bounds;
            Rect[] cells = GridFracture.Generate(new Rect(bounds.min.x, bounds.min.y, bounds.size.x, bounds.size.y), columns, rows, jitter, seed);
            var data = new FragmentData[cells.Length];
            for (int i = 0; i < cells.Length; i++)
            {
                Rect r = cells[i];
                data[i] = FragmentData.Create(sprite, "grid-" + i, new[] { r.min, new Vector2(r.xMax, r.yMin), r.max, new Vector2(r.xMin, r.yMax) });
            }
            return data;
        }
    }
}
