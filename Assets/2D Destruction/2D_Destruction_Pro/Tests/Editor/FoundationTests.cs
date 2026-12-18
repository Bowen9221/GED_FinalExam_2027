using System;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ERAGANX.DestructionPro.Tests
{
    public class FoundationTests
    {
        [TestCase(2, 2)] [TestCase(3, 3)] [TestCase(4, 4)] [TestCase(8, 8)]
        public void GridCoversBoundsWithoutGaps(int columns, int rows)
        {
            var bounds = new Rect(-2f, -1f, 7f, 3f);
            var cells = GridFracture.Generate(bounds, columns, rows, 0.49f, 42);
            Assert.That(cells.Length, Is.EqualTo(columns * rows));
            float area = 0f;
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < columns; x++)
                {
                    Rect cell = cells[y * columns + x];
                    Assert.That(cell.width, Is.GreaterThan(0f));
                    Assert.That(cell.height, Is.GreaterThan(0f));
                    if (x > 0) Assert.That(cell.xMin, Is.EqualTo(cells[y * columns + x - 1].xMax).Within(1e-5f));
                    if (y > 0) Assert.That(cell.yMin, Is.EqualTo(cells[(y - 1) * columns + x].yMax).Within(1e-5f));
                    area += cell.width * cell.height;
                }
            Assert.That(area, Is.EqualTo(bounds.width * bounds.height).Within(1e-4f));
            Assert.That(cells[0].min, Is.EqualTo(bounds.min));
            Assert.That(cells[cells.Length - 1].max, Is.EqualTo(bounds.max));
        }

        [Test]
        public void GridSeedIsDeterministicAndDoesNotConsumeUnityRandom()
        {
            var state = UnityEngine.Random.state;
            var first = GridFracture.Generate(new Rect(0, 0, 1, 1), 4, 4, 0.3f, 18);
            var second = GridFracture.Generate(new Rect(0, 0, 1, 1), 4, 4, 0.3f, 18);
            CollectionAssert.AreEqual(first, second);
            Assert.That(UnityEngine.Random.state, Is.EqualTo(state));
            CollectionAssert.AreNotEqual(first, GridFracture.Generate(new Rect(0, 0, 1, 1), 4, 4, 0.3f, 19));
        }

        [TestCase(0, 1)] [TestCase(-1, 2)]
        public void InvalidGridCountsAreRejected(int columns, int rows)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => GridFracture.Generate(new Rect(0, 0, 1, 1), columns, rows, 0, 0));
        }

        [Test]
        public void InvalidGeometryIsRejected()
        {
            Assert.Throws<ArgumentException>(() => GridFracture.Generate(new Rect(0, 0, 0, 1), 1, 1, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => GridFracture.Generate(new Rect(0, 0, 1, 1), 1, 1, float.NaN, 0));
        }

        [Test]
        public void MaterialProfileRejectsNonFiniteAndInvalidMass()
        {
            var profile = ScriptableObject.CreateInstance<DestructionMaterialProfile>();
            try
            {
                Assert.That(profile.TryValidate(out _), Is.True);
                profile.mass = 0f;
                Assert.That(profile.TryValidate(out _), Is.False);
                profile.mass = 1f;
                profile.gravityScale = float.NaN;
                Assert.That(profile.TryValidate(out _), Is.False);
            }
            finally { UnityEngine.Object.DestroyImmediate(profile); }
        }

        [Test]
        public void ImpactRejectsInvalidForceAndPosition()
        {
            Assert.That(new ImpactData { Force = 1f }.IsValid, Is.True);
            Assert.That(new ImpactData { Force = -1f }.IsValid, Is.False);
            Assert.That(new ImpactData { Position = new Vector2(float.NaN, 0) }.IsValid, Is.False);
        }

        [Test]
        public void PerformanceProfileAppliesSelectedGridAndPoolDefaults()
        {
            var owner = new GameObject("Profile target");
            var profile = ScriptableObject.CreateInstance<DestructionPerformanceProfile>();
            try
            {
                var target = owner.AddComponent<Destructible2D>();
                var pool = owner.GetComponent<FragmentPool>();
                profile.gridColumns = 4;
                profile.gridRows = 4;
                profile.maximumGridFragments = 8;
                profile.poolPrewarm = 12;
                profile.poolCapacity = 24;
                profile.allowPoolExpansion = false;
                target.performanceProfile = profile;

                Assert.That(target.ApplyPerformanceProfile(), Is.True);
                Assert.That(target.columns, Is.EqualTo(4));
                Assert.That(target.rows, Is.EqualTo(4));
                Assert.That(pool.poolSize, Is.EqualTo(12));
                Assert.That(pool.maximumSize, Is.EqualTo(24));
                Assert.That(pool.autoExpand, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(owner);
                Object.DestroyImmediate(profile);
            }
        }

        [Test]
        public void GridAndPoolAcceptCapacityAboveFormerLiteThreshold()
        {
            var cells = GridFracture.Generate(new Rect(0, 0, 1, 1), 7, 7, 0, 0);
            Assert.That(cells.Length, Is.EqualTo(49));
            var owner = new GameObject("Expanded pool");
            try
            {
                var pool = owner.AddComponent<FragmentPool>();
                pool.maximumSize = 64;
                pool.Prewarm(49);
                Assert.That(pool.maximumSize, Is.EqualTo(64));
                Assert.That(pool.TotalCount, Is.EqualTo(49));
            }
            finally { Object.DestroyImmediate(owner); }
        }

        [Test]
        public void ProfileDoesNotClampRowsColumnsOrPoolToFormerLiteLimits()
        {
            var owner = new GameObject("Expanded profile target");
            var profile = ScriptableObject.CreateInstance<DestructionPerformanceProfile>();
            try
            {
                var target = owner.AddComponent<Destructible2D>();
                var pool = owner.GetComponent<FragmentPool>();
                profile.gridColumns = 7;
                profile.gridRows = 8;
                profile.maximumGridFragments = 64;
                profile.poolCapacity = 64;
                profile.poolPrewarm = 49;
                profile.ApplyTo(target);
                Assert.That(target.columns, Is.EqualTo(7));
                Assert.That(target.rows, Is.EqualTo(8));
                Assert.That(pool.maximumSize, Is.EqualTo(64));
                Assert.That(pool.poolSize, Is.EqualTo(49));
            }
            finally { Object.DestroyImmediate(owner); Object.DestroyImmediate(profile); }
        }

        [Test]
        public void ProfileConfigurationSurvivesSerialization()
        {
            var profile = ScriptableObject.CreateInstance<DestructionMaterialProfile>();
            var restored = ScriptableObject.CreateInstance<DestructionMaterialProfile>();
            try
            {
                profile.physicsMode = FragmentPhysicsMode.Lightweight;
                profile.mass = 3f;
                profile.lifetime = 8f;
                profile.fadeDuration = 2f;
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(profile), restored);
                Assert.That(restored.physicsMode, Is.EqualTo(FragmentPhysicsMode.Lightweight));
                Assert.That(restored.mass, Is.EqualTo(3f));
                Assert.That(restored.lifetime, Is.EqualTo(8f));
                Assert.That(restored.fadeDuration, Is.EqualTo(2f));
                Assert.That(restored.TryValidate(out _), Is.True);
            }
            finally { UnityEngine.Object.DestroyImmediate(profile); UnityEngine.Object.DestroyImmediate(restored); }
        }
    }
}
