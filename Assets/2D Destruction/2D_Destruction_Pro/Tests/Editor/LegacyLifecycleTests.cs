using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ERAGANX.DestructionPro.Tests
{
    public class LegacyLifecycleTests
    {
        private readonly List<GameObject> objects = new List<GameObject>();

        private GameObject Create(string name)
        {
            var obj = new GameObject(name);
            objects.Add(obj);
            return obj;
        }

        private static object Invoke(object target, string method, params object[] args)
        {
            for (var type = target.GetType(); type != null; type = type.BaseType)
            {
                var methodInfo = type.GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                if (methodInfo != null) return methodInfo.Invoke(target, args);
            }
            Assert.Fail($"Could not find non-public method '{method}' on {target.GetType().Name} or its base classes.");
            return null;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var obj in objects) Object.DestroyImmediate(obj);
            objects.Clear();
        }

        [Test]
        public void MissingColliderDoesNotThrowDuringPredictiveDetection()
        {
            var exploder = Create("Owner").AddComponent<Mobile2DExploder>();
            Assert.DoesNotThrow(() => Invoke(exploder, "FixedUpdate"));
        }

        [Test]
        public void InitializationUsesOwnersPoolInsteadOfGlobalSingleton()
        {
            var first = Create("First").AddComponent<FragmentPool>();
            FragmentPool.Instance = first;
            var second = Create("Second").AddComponent<Mobile2DExploder>();
            Invoke(second, "Initialize");
            var selected = typeof(Destructible2D)
                .GetField("fragmentPool", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(second);
            Assert.That(selected, Is.SameAs(second.GetComponent<FragmentPool>()));
            Assert.That(selected, Is.Not.SameAs(first));
        }

        [Test]
        public void Destructible2DIsTheCoreAndCanBeUsedDirectly()
        {
            Assert.That(typeof(Destructible2D).IsAssignableFrom(typeof(Mobile2DExploder)), Is.True);
            var direct = Create("Core owner").AddComponent<Destructible2D>();
            Assert.That(direct, Is.Not.Null);
            Assert.That(direct.GetComponent<SpriteRenderer>(), Is.Not.Null);
            Assert.That(direct.GetComponent<Rigidbody2D>(), Is.Not.Null);
            Assert.That(direct.GetComponent<FragmentPool>(), Is.Not.Null);
            Assert.That(direct, Is.InstanceOf<IDestructible>());
        }

        [Test]
        public void LegacyMobileLifecycleEventsRemainCompatible()
        {
            var legacy = Create("Legacy owner").AddComponent<Mobile2DExploder>();
            var core = legacy.GetComponent<Destructible2D>();
            int coreNotifications = 0, legacyNotifications = 0;
            core.Destroyed += _ => coreNotifications++;
            legacy.Destroyed += _ => legacyNotifications++;
            Invoke(legacy, "RaiseDestroyed");
            Assert.That(coreNotifications, Is.EqualTo(1));
            Assert.That(legacyNotifications, Is.EqualTo(1));
        }
    }
}
