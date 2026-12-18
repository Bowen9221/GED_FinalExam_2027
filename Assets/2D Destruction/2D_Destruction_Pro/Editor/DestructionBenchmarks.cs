using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ERAGANX.DestructionPro.EditorScripts
{
    /// <summary>Reproducible CPU microbenchmarks. These deliberately do not claim rendered frame rates.</summary>
    public static class DestructionBenchmarks
    {
        [Serializable] private sealed class Measurement
        {
            public string operation;
            public int fragments, iterations;
            public double millisecondsPerIteration;
            public long allocatedBytes;
        }
        [Serializable] private sealed class Report
        {
            public string unityVersion, operatingSystem, processor, utc;
            public bool allocationCounterSupported;
            public string scope = "Editor CPU microbenchmarks; backend integration includes managed/native copies and job completion. Excludes rendering, Rigidbody2D contacts, VFX and device frame time. Not an FPS guarantee.";
            public List<Measurement> measurements = new List<Measurement>();
        }

        [MenuItem("Tools/2D Destruction/Run CPU Microbenchmarks")]
        public static void Run()
        {
            var report = new Report { unityVersion = Application.unityVersion, operatingSystem = SystemInfo.operatingSystem,
                processor = SystemInfo.processorType, utc = DateTime.UtcNow.ToString("O") };
            long calibrationBefore = GC.GetAllocatedBytesForCurrentThread();
            var calibration = new byte[4096];
            report.allocationCounterSupported = GC.GetAllocatedBytesForCurrentThread() - calibrationBefore >= calibration.Length;
            GC.KeepAlive(calibration);
            foreach (int count in new[] { 10, 100, 500, 1000 })
            {
                var states = new FragmentMotion[count];
                for (int i = 0; i < count; i++) states[i].Velocity = new Vector2(1, 2);
                Action integrate = () =>
                {
                    for (int i = 0; i < count; i++) FragmentSimulation.Step(ref states[i], new Vector2(0, -9.81f), 0.1f, 0.1f, 1f / 60f);
                };
                Measure(report, "managed-state-integration", count, 600, integrate);
                int gridCount = count;
                Measure(report, "grid-generation-cold", gridCount, 100,
                    () => GridFracture.Generate(new Rect(-5, -5, 10, 10), gridCount, 1, 0.2f, 42));
                var owner = new GameObject("Destruction Benchmark Pool");
                try
                {
                    var pool = owner.AddComponent<FragmentPool>();
                    pool.maximumSize = count;
                    pool.Prewarm(pool.maximumSize);
                    var checkouts = new GameObject[pool.maximumSize];
                    Action recycle = () =>
                    {
                        for (int i = 0; i < checkouts.Length; i++) checkouts[i] = pool.GetFragment();
                        for (int i = 0; i < checkouts.Length; i++) pool.ReturnFragment(checkouts[i]);
                    };
                    Measure(report, "prewarmed-pool-checkout-return", pool.maximumSize, 100, recycle);
                }
                finally { UnityEngine.Object.DestroyImmediate(owner); }
            }
            const string directory = "Documentation/Benchmarks";
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "editor-microbenchmarks.json"), JsonUtility.ToJson(report, true));
            UnityEngine.Debug.Log("2D Destruction: CPU measurements written to Documentation/Benchmarks/editor-microbenchmarks.json. These are not player/device FPS measurements.");
        }

        private static void Measure(Report report, string operation, int count, int iterations, Action action)
        {
            for (int warmup = 0; warmup < 10; warmup++) action();
            var watch = new Stopwatch();
            long allocated = GC.GetAllocatedBytesForCurrentThread();
            watch.Start();
            for (int i = 0; i < iterations; i++) action();
            watch.Stop();
            allocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
            if (!report.allocationCounterSupported) allocated = -1;
            report.measurements.Add(new Measurement { operation = operation, fragments = count, iterations = iterations,
                millisecondsPerIteration = watch.Elapsed.TotalMilliseconds / iterations, allocatedBytes = allocated });
        }
    }
}
