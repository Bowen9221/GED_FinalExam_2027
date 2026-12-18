using System;
using UnityEngine;

namespace ERAGANX.DestructionPro
{
    /// <summary>Deterministic local-space grid with shared jittered edges and no gaps or overlaps.</summary>
    public static class GridFracture
    {
        /// <summary>Generates seeded cells. Call during setup and reuse the resulting geometry.</summary>
        public static Rect[] Generate(Rect bounds, int columns, int rows, float jitter, int seed)
        {
            if (columns < 1 || rows < 1)
                throw new ArgumentOutOfRangeException(nameof(columns), "Grid rows and columns must be positive.");
            if (!ImpactData.Finite(bounds.x) || !ImpactData.Finite(bounds.y) ||
                !ImpactData.Finite(bounds.width) || !ImpactData.Finite(bounds.height) ||
                bounds.width <= 0f || bounds.height <= 0f || !ImpactData.Finite(bounds.xMax) || !ImpactData.Finite(bounds.yMax))
                throw new ArgumentException("Grid bounds must have finite positive dimensions.", nameof(bounds));
            if (!ImpactData.Finite(jitter) || jitter < 0f || jitter > 0.49f)
                throw new ArgumentOutOfRangeException(nameof(jitter), "Jitter must be in [0,0.49].");
            var random = new System.Random(seed);
            var xs = Edges(bounds.xMin, bounds.width, columns, jitter, random);
            var ys = Edges(bounds.yMin, bounds.height, rows, jitter, random);
            var cells = new Rect[columns * rows];
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < columns; x++)
                    cells[y * columns + x] = Rect.MinMaxRect(xs[x], ys[y], xs[x + 1], ys[y + 1]);
            return cells;
        }

        private static float[] Edges(float start, float length, int count, float jitter, System.Random random)
        {
            var edges = new float[count + 1];
            edges[0] = start;
            edges[count] = start + length;
            for (int i = 1; i < count; i++)
                edges[i] = start + (i + ((float)random.NextDouble() * 2f - 1f) * jitter) * length / count;
            return edges;
        }
    }
}
