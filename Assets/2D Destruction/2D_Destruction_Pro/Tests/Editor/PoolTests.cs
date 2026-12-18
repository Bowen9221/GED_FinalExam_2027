using NUnit.Framework;
using UnityEngine;

namespace ERAGANX.DestructionPro.Tests
{
    public class PoolTests
    {
        private GameObject owner;
        private FragmentPool pool;
        [SetUp] public void Setup()
        {
            owner = new GameObject("Pool Test");
            pool = owner.AddComponent<FragmentPool>();
            pool.maximumSize = 4;
        }
        [TearDown] public void Cleanup() => Object.DestroyImmediate(owner);

        [Test] public void InactiveCheckoutCannotBeLeasedTwice()
        {
            var first = pool.GetFragment();
            var second = pool.GetFragment();
            Assert.That(first, Is.Not.SameAs(second));
            Assert.That(pool.ActiveCount, Is.EqualTo(2));
        }

        [Test] public void ReuseClearsPhysicsAndRenderState()
        {
            var first = pool.GetFragment();
            var rb = first.GetComponent<Rigidbody2D>();
            rb.angularVelocity = 30f;
            rb.linearVelocity = new Vector2(8, 9);
            first.transform.localScale = Vector3.one * 0.25f;
            Assert.That(pool.ReturnFragment(first), Is.True);
            Assert.That(pool.ReturnFragment(first), Is.False);
            var second = pool.GetFragment();
            Assert.That(second, Is.SameAs(first));
            Assert.That(rb.linearVelocity, Is.EqualTo(Vector2.zero));
            Assert.That(rb.angularVelocity, Is.Zero);
            Assert.That(second.transform.localScale, Is.EqualTo(Vector3.one));
            Assert.That(second.GetComponent<MeshRenderer>().sharedMaterial, Is.Null);
        }

        [Test] public void CapacityAndForeignReturnAreBounded()
        {
            Assert.That(pool.EnsureAvailable(5), Is.False);
            Assert.That(pool.TotalCount, Is.Zero);
            Assert.That(pool.ReturnFragment(owner), Is.False);
            pool.Prewarm(4);
            pool.autoExpand = false;
            for (int i = 0; i < 4; i++) pool.GetFragment();
            Assert.That(pool.EnsureAvailable(1), Is.False);
            Assert.That(pool.TotalCount, Is.EqualTo(4));
        }
    }
}
