using System;
using System.Collections.Generic;
using UnityEngine;

namespace ERAGANX.DestructionPro
{
    public static partial class PolygonGeometry
    {
        /// <summary>Validates a simple closed region and triangulates concavity without changing its boundary.</summary>
        public static List<Vector2[]> TriangulateRegion(IReadOnlyList<Vector2> input)
        {
            if (input == null || input.Count < 3 || input.Count > 256) throw new ArgumentException("Polygon Cut requires 3–256 vertices.");
            var points = new List<Vector2>(input);
            if ((points[0] - points[points.Count - 1]).sqrMagnitude < 1e-14f) points.RemoveAt(points.Count - 1);
            if (points.Count < 3) throw new ArgumentException("Polygon Cut requires three distinct vertices.");
            for (int i = 0; i < points.Count; i++)
            {
                Vector2 a = points[i], b = points[(i + 1) % points.Count];
                if (!ImpactData.Finite(a.x) || !ImpactData.Finite(a.y) || (a - b).sqrMagnitude < 1e-12f)
                    throw new ArgumentException("Polygon vertices must be finite and adjacent vertices distinct.");
                for (int j = i + 1; j < points.Count; j++)
                {
                    if (j == (i + 1) % points.Count || (j + 1) % points.Count == i) continue;
                    if (SegmentsIntersect(a, b, points[j], points[(j + 1) % points.Count]))
                        throw new ArgumentException("Polygon self-intersects or touches itself. Move the highlighted region's vertices before closing.");
                }
            }
            if (!ImpactData.Finite(Area(points)) || Area(points) < 1e-8f) throw new ArgumentException("Polygon region has insufficient area.");
            double signed = 0;
            for (int i = 0; i < points.Count; i++) signed += Cross(points[i], points[(i + 1) % points.Count]);
            if (signed < 0) points.Reverse();
            // Collinear forward vertices carry no geometry; removing them avoids zero-area ears.
            for (int i = points.Count - 1; i >= 0 && points.Count > 3; i--)
            {
                Vector2 a = points[(i + points.Count - 1) % points.Count], b = points[i], c = points[(i + 1) % points.Count];
                if (Math.Abs(Cross(b - a, c - b)) < 1e-10 && Vector2.Dot(b - a, c - b) >= 0) points.RemoveAt(i);
            }
            bool convex = true;
            for (int i = 0; i < points.Count; i++)
                if (Cross(points[(i + 1) % points.Count] - points[i], points[(i + 2) % points.Count] - points[(i + 1) % points.Count]) < -1e-10) { convex = false; break; }
            // Preserve convex authored regions directly; triangulating them before subtraction needlessly multiplies remainder cells.
            if (convex) return new List<Vector2[]> { Normalize(points) };
            var result = new List<Vector2[]>();
            while (points.Count > 3)
            {
                bool found = false;
                for (int i = 0; i < points.Count; i++)
                {
                    int before = (i + points.Count - 1) % points.Count, after = (i + 1) % points.Count;
                    Vector2 a = points[before], b = points[i], c = points[after];
                    if (Cross(b - a, c - b) <= 1e-10) continue;
                    bool occupied = false;
                    for (int j = 0; j < points.Count; j++)
                        if (j != before && j != i && j != after && InTriangle(points[j], a, b, c)) { occupied = true; break; }
                    if (occupied) continue;
                    result.Add(new[] { a, b, c }); points.RemoveAt(i); found = true; break;
                }
                if (!found) throw new ArgumentException("Polygon could not be triangulated. Remove overlapping or near-degenerate edges.");
            }
            result.Add(Normalize(points));
            return result;
        }

        private static bool InTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c) =>
            Cross(b - a, p - a) >= -1e-10 && Cross(c - b, p - b) >= -1e-10 && Cross(a - c, p - c) >= -1e-10;

        private static bool SegmentsIntersect(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            double x = Cross(b - a, c - a), y = Cross(b - a, d - a), z = Cross(d - c, a - c), w = Cross(d - c, b - c);
            if (((x > 0 && y < 0) || (x < 0 && y > 0)) && ((z > 0 && w < 0) || (z < 0 && w > 0))) return true;
            return (Math.Abs(x) < 1e-10 && OnSegment(a, b, c)) || (Math.Abs(y) < 1e-10 && OnSegment(a, b, d)) ||
                (Math.Abs(z) < 1e-10 && OnSegment(c, d, a)) || (Math.Abs(w) < 1e-10 && OnSegment(c, d, b));
        }
        private static bool OnSegment(Vector2 a, Vector2 b, Vector2 p) => p.x >= Mathf.Min(a.x, b.x) - 1e-7f &&
            p.x <= Mathf.Max(a.x, b.x) + 1e-7f && p.y >= Mathf.Min(a.y, b.y) - 1e-7f && p.y <= Mathf.Max(a.y, b.y) + 1e-7f;

        /// <summary>Partitions existing convex cells into one region and its exact remainder, including holes.</summary>
        public static void PartitionRegion(FragmentData source, IReadOnlyList<Vector2[]> region, int vertexBudget,
            out List<Vector2[]> inside, out List<Vector2[]> outside)
        {
            inside = new List<Vector2[]>(); outside = new List<Vector2[]>();
            for (int i = 0; i < source.PartCount; i++) outside.Add(source.GetPart(i));
            foreach (var triangle in region)
            {
                var remainder = new List<Vector2[]>();
                foreach (var cell in outside)
                {
                    Vector2[] current = cell;
                    for (int edge = 0; edge < triangle.Length && current != null; edge++)
                    {
                        Vector2 a = triangle[edge], b = triangle[(edge + 1) % triangle.Length];
                        if (TrySplit(current, a, b, false, out var left, out var right))
                        { remainder.Add(right); current = left; }
                        else if (Cross(b - a, Centroid(current) - a) < 0) { remainder.Add(current); current = null; }
                    }
                    if (current != null) inside.Add(current);
                    CheckBudget(inside, remainder, vertexBudget);
                }
                outside = remainder;
            }
            CheckBudget(inside, outside, vertexBudget);
        }

        private static void CheckBudget(List<Vector2[]> a, List<Vector2[]> b, int budget)
        {
            int vertices = 0;
            foreach (var cell in a) vertices += cell.Length;
            foreach (var cell in b) vertices += cell.Length;
            if (vertices > budget || a.Count + b.Count > 4096) throw new InvalidOperationException("Polygon operation exceeds the configured geometry complexity budget.");
        }

        public static bool SplitParts(FragmentData source, Vector2 start, Vector2 end,
            out List<Vector2[]> left, out List<Vector2[]> right)
        {
            left = new List<Vector2[]>(); right = new List<Vector2[]>();
            for (int i = 0; i < source.PartCount; i++)
            {
                var cell = source.GetPart(i);
                if (TrySplit(cell, start, end, false, out var a, out var b)) { left.Add(a); right.Add(b); }
                else if (Cross(end - start, Centroid(cell) - start) >= 0) left.Add(cell);
                else right.Add(cell);
            }
            return left.Count > 0 && right.Count > 0;
        }
    }
}
