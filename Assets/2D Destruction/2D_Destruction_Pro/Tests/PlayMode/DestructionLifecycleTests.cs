using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ERAGANX.DestructionPro.Tests
{
    public class DestructionLifecycleTests
    {
        private GameObject owner;
        private Sprite sprite;
        private Texture2D texture;
        private DestructionMaterialProfile profile;

        [UnityTest]
        public IEnumerator DestructionExpiryAndRestoreReuseCachedMeshes()
        {
            owner = new GameObject("Lifecycle Test");
            owner.SetActive(false);
            texture = new Texture2D(32, 32);
            sprite = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.25f, 0.75f), 32);
            var renderer = owner.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            var collider = owner.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            var pool = owner.AddComponent<FragmentPool>();
            pool.poolSize = 4;
            var component = owner.AddComponent<Destructible2D>();
            component.columns = component.rows = 2;
            component.fragmentLifetime = 0f;
            component.reassembleSpeed = 100000f;
            component.fragmentColliderType = ColliderType.Box;
            owner.transform.SetPositionAndRotation(new Vector3(2, 3, 0), Quaternion.Euler(0, 0, 35));
            owner.transform.localScale = new Vector3(2, 3, 1);
            owner.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            owner.SetActive(true);
            component.GenerateCache();
            int count = Resources.FindObjectsOfTypeAll<Mesh>().Length;
            component.ApplyImpact(new ImpactData { Position = owner.transform.position, Force = 2f });
            Assert.That(component.IsDestroyed, Is.True);
            Assert.That(renderer.enabled, Is.False);
            Assert.That(collider.enabled, Is.False);
            yield return null;
            yield return null;
            Assert.That(pool.ActiveCount, Is.Zero, "Expired fragments must return to their owning pool.");
            component.Reassemble();
            for (int i = 0; i < 5 && component.IsDestroyed; i++) yield return null;
            Assert.That(component.IsDestroyed, Is.False);
            Assert.That(renderer.enabled, Is.True);
            Assert.That(collider.enabled, Is.True);
            Assert.That(collider.isTrigger, Is.True);
            component.GenerateCache();
            Assert.That(Resources.FindObjectsOfTypeAll<Mesh>().Length, Is.EqualTo(count));
            component.Explode();
            Assert.That(pool.TotalCount, Is.EqualTo(4), "Repeated destruction must reuse the prewarmed pool.");
            owner.SetActive(false);
            Assert.That(component.IsDestroyed, Is.False);
            Assert.That(pool.ActiveCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator LightweightFragmentsMoveWithoutRigidbodySimulationAndAutoResetRetainsThem()
            => ExerciseBallisticMode(FragmentPhysicsMode.Lightweight);

        private IEnumerator ExerciseBallisticMode(FragmentPhysicsMode mode)
        {
            owner = new GameObject("Managed Test");
            owner.SetActive(false);
            texture = new Texture2D(16, 16);
            sprite = Sprite.Create(texture, new Rect(0, 0, 16, 16), Vector2.one * 0.5f, 16);
            owner.AddComponent<SpriteRenderer>().sprite = sprite;
            var pool = owner.AddComponent<FragmentPool>();
            pool.poolSize = 4;
            var component = owner.AddComponent<Destructible2D>();
            component.columns = component.rows = 2;
            component.autoReset = true;
            component.resetDelay = 100f;
            component.reassembleSpeed = 100000f;
            profile = ScriptableObject.CreateInstance<DestructionMaterialProfile>();
            profile.physicsMode = mode;
            profile.gravityScale = 0f;
            profile.lifetime = 0f;
            component.materialProfile = profile;
            owner.SetActive(true);
            component.ApplyImpact(new ImpactData { Direction = Vector2.right, Force = 10f });
            MeshRenderer fragment = null;
            foreach (var candidate in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
                if (candidate.name == "ERAGANX_Fragment") { fragment = candidate; break; }
            Assert.That(fragment, Is.Not.Null);
            Assert.That(fragment.GetComponent<Rigidbody2D>().simulated, Is.False);
            float startX = fragment.transform.position.x;
            yield return null;
            yield return null;
            Assert.That(fragment.transform.position.x, Is.GreaterThan(startX));
            Assert.That(pool.ActiveCount, Is.EqualTo(4), "Auto reset retains fragments even beyond the normal lifetime.");
            component.Reassemble();
            for (int i = 0; i < 5 && component.IsDestroyed; i++) yield return null;
            Assert.That(component.IsDestroyed, Is.False);
            Assert.That(pool.ActiveCount, Is.Zero);
            Assert.That(owner.GetComponent<Rigidbody2D>().simulated, Is.True);
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            Object.Destroy(owner);
            Object.Destroy(sprite);
            Object.Destroy(texture);
            Object.Destroy(profile);
            yield return null;
        }

        [UnityTest]
        public IEnumerator RepeatedDestructionWorksAtIncreasingGridCounts()
        {
            texture = new Texture2D(16, 16);
            sprite = Sprite.Create(texture, new Rect(0, 0, 16, 16), Vector2.one * 0.5f, 16);
            profile = ScriptableObject.CreateInstance<DestructionMaterialProfile>();
            profile.physicsMode = FragmentPhysicsMode.Lightweight;
            profile.lifetime = 0f;
            foreach (int count in new[] { 10, 24, 49 })
            {
                owner = new GameObject("Stress " + count);
                owner.SetActive(false);
                owner.AddComponent<SpriteRenderer>().sprite = sprite;
                var pool = owner.AddComponent<FragmentPool>();
                pool.poolSize = pool.maximumSize = count;
                pool.autoExpand = false;
                var component = owner.AddComponent<Destructible2D>();
                component.columns = count;
                component.rows = 1;
                component.materialProfile = profile;
                component.reassembleSpeed = 100000f;
                owner.SetActive(true);
                for (int repeat = 0; repeat < 3; repeat++)
                {
                    component.Explode();
                    Assert.That(pool.ActiveCount, Is.EqualTo(count));
                    yield return null;
                    yield return null;
                    Assert.That(pool.ActiveCount, Is.Zero);
                    Assert.That(pool.TotalCount, Is.EqualTo(count));
                    component.Reassemble();
                    for (int frame = 0; frame < 5 && component.IsDestroyed; frame++) yield return null;
                    Assert.That(component.IsDestroyed, Is.False);
                }
                Object.Destroy(owner);
                yield return null;
            }
        }
    }
}
