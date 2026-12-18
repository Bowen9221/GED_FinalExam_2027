using System;
using System.Collections.Generic;
using UnityEngine;

namespace ERAGANX.DestructionPro
{
    /// <summary>Validated convex polygon operations shared by authoring and runtime slicing.</summary>
    public static partial class PolygonGeometry
    {
        public static float Area(IReadOnlyList<Vector2> points)
        {
            double sum = 0;
            for (int i = 0; i < points.Count; i++)
            {
                Vector2 a = points[i], b = points[(i + 1) % points.Count];
                sum += (double)a.x * b.y - (double)a.y * b.x;
            }
            return (float)(Math.Abs(sum) * 0.5);
        }

        public static Vector2 Centroid(IReadOnlyList<Vector2> points)
        {
            double area = 0, x = 0, y = 0;
            for (int i = 0; i < points.Count; i++)
            {
                Vector2 a = points[i], b = points[(i + 1) % points.Count];
                double cross = (double)a.x * b.y - (double)a.y * b.x;
                area += cross; x += (a.x + b.x) * cross; y += (a.y + b.y) * cross;
            }
            if (Math.Abs(area) < 1e-14) throw new ArgumentException("Polygon has zero area.");
            return new Vector2((float)(x / (3 * area)), (float)(y / (3 * area)));
        }

        public static Rect Bounds(IReadOnlyList<Vector2> points)
        {
            Vector2 min = points[0], max = min;
            for (int i = 1; i < points.Count; i++) { min = Vector2.Min(min, points[i]); max = Vector2.Max(max, points[i]); }
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        /// <summary>Copies and normalizes a simple convex contour. Unsupported topology fails explicitly.</summary>
        public static Vector2[] Normalize(IReadOnlyList<Vector2> input)
        {
            if (input == null || input.Count < 3 || input.Count > 256) throw new ArgumentException("A convex fragment needs 3–256 vertices.");
            var points = new List<Vector2>(input.Count);
            foreach (Vector2 p in input)
            {
                if (!ImpactData.Finite(p.x) || !ImpactData.Finite(p.y)) throw new ArgumentException("Polygon coordinates must be finite.");
                if (points.Count == 0 || (points[points.Count - 1] - p).sqrMagnitude > 1e-14f) points.Add(p);
            }
            if (points.Count > 1 && (points[0] - points[points.Count - 1]).sqrMagnitude < 1e-14f) points.RemoveAt(points.Count - 1);
            if (points.Count < 3 || Area(points) < 1e-10f) throw new ArgumentException("Polygon has insufficient area.");
            double signed = 0;
            for (int i = 0; i < points.Count; i++) signed += Cross(points[i], points[(i + 1) % points.Count]);
            if (signed < 0) points.Reverse();
            for (int i = 0; i < points.Count; i++)
                for (int j = 0; j < points.Count; j++)
                    if (Cross(points[(i + 1) % points.Count] - points[i], points[j] - points[i]) < -1e-7)
                        throw new ArgumentException("Only simple convex contours are supported. Use a convex sprite outline or explicitly select Full Rect in Sprite import settings.");
            return points.ToArray();
        }

        public static bool Contains(IReadOnlyList<Vector2> polygon, Vector2 point)
        {
            for (int i = 0; i < polygon.Count; i++)
                if (Cross(polygon[(i + 1) % polygon.Count] - polygon[i], point - polygon[i]) < -1e-7) return false;
            return true;
        }

        /// <summary>Splits actual geometry. Finite segments must span both polygon boundary intersections.</summary>
        public static bool TrySplit(IReadOnlyList<Vector2> polygon, Vector2 start, Vector2 end, bool finiteSegment,
            out Vector2[] left, out Vector2[] right)
        {
            left = right = null;
            if (polygon == null || polygon.Count < 3) return false;
            if (!ImpactData.Finite(start.x) || !ImpactData.Finite(start.y) || !ImpactData.Finite(end.x) || !ImpactData.Finite(end.y)) return false;
            Vector2 direction = end - start;
            float length = direction.magnitude;
            if (!ImpactData.Finite(length) || length < 1e-7f) return false;
            Vector2 normal = new Vector2(-direction.y, direction.x) / length;
            Rect bounds = Bounds(polygon);
            float epsilon = Mathf.Max(bounds.width, bounds.height) * 1e-6f;
            bool positive = false, negative = false;
            float minT = float.PositiveInfinity, maxT = float.NegativeInfinity;
            for (int i = 0; i < polygon.Count; i++)
            {
                Vector2 a = polygon[i], b = polygon[(i + 1) % polygon.Count];
                float da = Vector2.Dot(a - start, normal), db = Vector2.Dot(b - start, normal);
                positive |= da > epsilon; negative |= da < -epsilon;
                if (Mathf.Abs(da) <= epsilon)
                {
                    float t = Vector2.Dot(a - start, direction) / direction.sqrMagnitude;
                    minT = Mathf.Min(minT, t); maxT = Mathf.Max(maxT, t);
                }
                if ((da > 0 && db < 0) || (da < 0 && db > 0))
                {
                    Vector2 hit = Vector2.LerpUnclamped(a, b, da / (da - db));
                    float t = Vector2.Dot(hit - start, direction) / direction.sqrMagnitude;
                    minT = Mathf.Min(minT, t); maxT = Mathf.Max(maxT, t);
                }
            }
            if (!positive || !negative || (finiteSegment && (minT < -1e-5f || maxT > 1.00001f))) return false;
            try
            {
                left = Clip(polygon, start, normal);
                right = Clip(polygon, start, -normal);
            }
            catch (ArgumentException)
            {
                left = right = null;
                return false;
            }
            return left.Length >= 3 && right.Length >= 3;
        }

        private static Vector2[] Clip(IReadOnlyList<Vector2> polygon, Vector2 origin, Vector2 normal)
        {
            var output = new List<Vector2>(polygon.Count + 2);
            for (int i = 0; i < polygon.Count; i++)
            {
                Vector2 a = polygon[i], b = polygon[(i + 1) % polygon.Count];
                float da = Vector2.Dot(a - origin, normal), db = Vector2.Dot(b - origin, normal);
                if (da >= 0) output.Add(a);
                if ((da >= 0) != (db >= 0)) output.Add(Vector2.LerpUnclamped(a, b, da / (da - db)));
            }
            return Normalize(output);
        }

        /// <summary>Extracts the actual sprite mesh boundary; rejects holes, disconnected and concave contours.</summary>
        public static Vector2[] SpriteOutline(Sprite sprite)
        {
            if (sprite == null) throw new ArgumentNullException(nameof(sprite));
            Vector2[] vertices = sprite.vertices;
            ushort[] triangles = sprite.triangles;
            var edges = new Dictionary<ulong, int>();
            for (int i = 0; i < triangles.Length; i += 3)
                for (int j = 0; j < 3; j++)
                {
                    uint a = triangles[i + j], b = triangles[i + (j + 1) % 3];
                    ulong key = ((ulong)Math.Min(a, b) << 32) | Math.Max(a, b);
                    edges.TryGetValue(key, out int count); edges[key] = count + 1;
                }
            var adjacent = new Dictionary<int, List<int>>();
            int boundaryCount = 0, first = int.MaxValue;
            foreach (var edge in edges)
            {
                if (edge.Value != 1) continue;
                int a = (int)(edge.Key >> 32), b = (int)(edge.Key & uint.MaxValue);
                if (!adjacent.ContainsKey(a)) adjacent[a] = new List<int>(2);
                if (!adjacent.ContainsKey(b)) adjacent[b] = new List<int>(2);
                adjacent[a].Add(b); adjacent[b].Add(a); boundaryCount++; first = Math.Min(first, Math.Min(a, b));
            }
            if (boundaryCount < 3) throw new ArgumentException("Sprite has no usable polygon boundary.");
            var points = new List<Vector2>();
            int previous = -1, current = first;
            do
            {
                if (!adjacent.TryGetValue(current, out var neighbours) || neighbours.Count != 2 || points.Count >= boundaryCount)
                    throw new ArgumentException("Sprite has unsupported disconnected or non-manifold geometry.");
                points.Add(vertices[current]);
                int next = neighbours[0] == previous ? neighbours[1] : neighbours[0];
                previous = current; current = next;
            } while (current != first);
            if (points.Count != boundaryCount) throw new ArgumentException("Sprite holes and disconnected outlines are not supported by this convex slicing source.");
            return Normalize(points);
        }

        private static double Cross(Vector2 a, Vector2 b) => (double)a.x * b.y - (double)a.y * b.x;
    }
}
