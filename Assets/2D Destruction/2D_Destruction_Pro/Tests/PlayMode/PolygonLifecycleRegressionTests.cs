using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace ERAGANX.DestructionPro.Tests
{
    public class PolygonLifecycleRegressionTests
    {
        private GameObject owner;
        private Sprite sprite;
        private Texture2D texture;
        private DestructionMaterialProfile profile;

        [UnityTest]
        public IEnumerator FiftyGridPolygonExplosionResetCyclesWithoutProfileKeepTenEntryPoolValid()
            => RunRepeatedLifecycle(false);

        [UnityTest]
        public IEnumerator FiftyGridPolygonExplosionResetCyclesWithPolygonProfileKeepTenEntryPoolValid()
            => RunRepeatedLifecycle(true);


        private IEnumerator RunRepeatedLifecycle(bool useProfile)
        {
            owner = new GameObject(useProfile ? "PolygonProfile Lifecycle" : "NoProfile Lifecycle");
            owner.SetActive(false);
            texture = new Texture2D(64, 64);
            sprite = Sprite.Create(texture, new Rect(0, 0, 64, 64), Vector2.one * 0.5f, 32);
            SpriteRenderer sourceRenderer = owner.AddComponent<SpriteRenderer>();
            sourceRenderer.sprite = sprite;
            Rigidbody2D sourceBody = owner.AddComponent<Rigidbody2D>();
            FragmentPool pool = owner.AddComponent<FragmentPool>();
            pool.poolSize = pool.maximumSize = 10;
            pool.autoExpand = false;

            PolygonCollider2D sourceCollider = owner.AddComponent<PolygonCollider2D>();
            Vector2[][] sourcePaths = FragmentMeshBuilder.ColliderPaths(
                FragmentData.Create(sprite, "lifecycle-source", PolygonGeometry.SpriteOutline(sprite)));
            sourceCollider.pathCount = sourcePaths.Length;
            for (int i = 0; i < sourcePaths.Length; i++) sourceCollider.SetPath(i, sourcePaths[i]);

            Destructible2D destructible = owner.AddComponent<Destructible2D>();
            destructible.columns = 3;
            destructible.rows = 3;
            destructible.fragmentColliderType = ColliderType.Polygon;
            destructible.autoReset = true;
            destructible.resetDelay = 30f;
            destructible.reassembleSpeed = 100000f;

            if (useProfile)
            {
                profile = ScriptableObject.CreateInstance<DestructionMaterialProfile>();
                profile.name = "PolygonProfile";
                profile.physicsMode = FragmentPhysicsMode.Rigidbody2D;
                profile.mass = 1f;
                profile.explosionForce = 2f;
                profile.angularSpeed = 45f;
                profile.lifetime = 30f;
                destructible.materialProfile = profile;
            }

            int expectedFragments = destructible.columns * destructible.rows;
            int resetRequests = 0;
            int restoredEvents = 0;
            destructible.OnReassembleRequested += _ =>
            {
                resetRequests++;
                // Deliberate event re-entry: this must be rejected before notifying again.
                destructible.ManualReset();
            };
            destructible.OnRestored += _ => restoredEvents++;

            owner.SetActive(true);
            destructible.GenerateCache();
            FieldInfo resetField = typeof(Destructible2D).GetField("resetSequence", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(resetField, Is.Not.Null, "The test observes the single owned reset coroutine.");

            for (int cycle = 0; cycle < 50; cycle++)
            {
                destructible.Explode();
                Assert.That(destructible.IsDestroyed, Is.True, $"Explosion {cycle} should start after restoration.");
                Assert.That(pool.ActiveCount, Is.EqualTo(expectedFragments));
                AssertActivePolygonFragmentsAreValid(owner);

                // The first cycle cancels the pending Auto Reset timer; subsequent cycles
                // exercise direct Inspector-style Manual Reset.
                destructible.ManualReset();
                Assert.That(destructible.IsReassembling, Is.True);
                Assert.That(resetRequests, Is.EqualTo(cycle + 1));
                object activeReset = resetField.GetValue(destructible);
                Assert.That(activeReset, Is.Not.Null);

                // Rapid alternating requests must neither restart reset nor create leases.
                for (int request = 0; request < 50; request++)
                {
                    destructible.ManualReset();
                    destructible.Explode();
                    Assert.That(resetField.GetValue(destructible), Is.SameAs(activeReset));
                    Assert.That(pool.ActiveCount, Is.EqualTo(expectedFragments));
                }

                for (int frame = 0; frame < 10 && destructible.IsDestroyed; frame++) yield return null;
                Assert.That(destructible.IsDestroyed, Is.False, $"Reset {cycle} should restore the source.");
                Assert.That(destructible.IsReassembling, Is.False);
                Assert.That(sourceRenderer.enabled, Is.True);
                Assert.That(sourceCollider.enabled, Is.True);
                Assert.That(sourceBody.simulated, Is.True);
                Assert.That(pool.ActiveCount, Is.Zero, "No fragment leases may remain after reset.");
                Assert.That(pool.AvailableCount, Is.EqualTo(10));
                Assert.That(pool.TotalCount, Is.EqualTo(10), "Repeated reset must reuse the fixed pool capacity.");
                AssertReturnedPolygonPoolIsClean(owner);
                Assert.That(restoredEvents, Is.EqualTo(cycle + 1));
                destructible.autoReset = false;
            }
        }

        private static void AssertActivePolygonFragmentsAreValid(GameObject sceneOwner)
        {
            int checkedFragments = 0;
            foreach (PolygonCollider2D collider in Resources.FindObjectsOfTypeAll<PolygonCollider2D>())
            {
                if (collider == null || collider.gameObject.name != "ERAGANX_Fragment" || collider.gameObject.scene != sceneOwner.scene || !collider.gameObject.activeInHierarchy) continue;
                checkedFragments++;
                Assert.That(collider.enabled, Is.True);
                Assert.That(collider.pathCount, Is.GreaterThan(0));
                for (int i = 0; i < collider.pathCount; i++)
                {
                    Vector2[] path = collider.GetPath(i);
                    Assert.That(path.Length, Is.GreaterThanOrEqualTo(3));
                    Assert.That(PolygonGeometry.Area(path), Is.GreaterThan(1e-10f));
                    foreach (Vector2 point in path)
                    {
                        Assert.That(float.IsNaN(point.x) || float.IsInfinity(point.x), Is.False);
                        Assert.That(float.IsNaN(point.y) || float.IsInfinity(point.y), Is.False);
                    }
                }
            }
            Assert.That(checkedFragments, Is.GreaterThan(0));
        }

        private static void AssertReturnedPolygonPoolIsClean(GameObject sceneOwner)
        {
            int checkedFragments = 0;
            foreach (PolygonCollider2D collider in Resources.FindObjectsOfTypeAll<PolygonCollider2D>())
            {
                if (collider == null || collider.gameObject.name != "ERAGANX_Fragment" || collider.gameObject.scene != sceneOwner.scene) continue;
                checkedFragments++;
                Assert.That(collider.gameObject.activeSelf, Is.False);
                Assert.That(collider.enabled, Is.False);
                Rigidbody2D body = collider.GetComponent<Rigidbody2D>();
                Assert.That(body.simulated, Is.False);
                Assert.That(body.bodyType, Is.EqualTo(RigidbodyType2D.Dynamic));
                Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero));
                Assert.That(body.angularVelocity, Is.Zero);
            }
            Assert.That(checkedFragments, Is.EqualTo(10));
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Object.Destroy(owner);
            Object.Destroy(profile);
            Object.Destroy(sprite);
            Object.Destroy(texture);
            yield return null;
        }
    }
}
