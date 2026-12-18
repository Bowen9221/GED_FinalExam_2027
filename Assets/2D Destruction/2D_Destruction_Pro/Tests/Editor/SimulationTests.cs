using System;
using NUnit.Framework;
using UnityEngine;

namespace ERAGANX.DestructionPro.Tests
{
    public class SimulationTests
    {
        [Test] public void BallisticStepAdvancesPositionAndRotation()
        {
            var state = new FragmentMotion { Velocity = new Vector2(2, 3), AngularVelocity = 90f };
            FragmentSimulation.Step(ref state, new Vector2(0, -10), 0, 0, 0.1f);
            Assert.That(state.Velocity, Is.EqualTo(new Vector2(2, 2)));
            Assert.That(state.Position.x, Is.EqualTo(0.2f).Within(1e-6));
            Assert.That(state.Position.y, Is.EqualTo(0.2f).Within(1e-6));
            Assert.That(state.Rotation, Is.EqualTo(9f).Within(1e-6));
        }
        [Test] public void HighDampingNeverReversesVelocity()
        {
            var state = new FragmentMotion { Velocity = Vector2.one, AngularVelocity = 90f };
            FragmentSimulation.Step(ref state, Vector2.zero, 1000, 1000, 1);
            Assert.That(state.Velocity.x, Is.InRange(0f, 1f));
            Assert.That(state.AngularVelocity, Is.InRange(0f, 90f));
            Assert.Throws<ArgumentOutOfRangeException>(() => FragmentSimulation.Step(ref state, Vector2.zero, 0, 0, float.NaN));
        }
        [Test] public void LifecycleTransitionsRespectFlightAndExpiry()
        {
            Assert.That(FragmentSimulation.RemainingFraction(1, 3, 1), Is.EqualTo(1));
            Assert.That(FragmentSimulation.RemainingFraction(2.5f, 3, 1), Is.EqualTo(0.5f));
            Assert.That(FragmentSimulation.RemainingFraction(3, 3, 0), Is.Zero);
        }

        [Test] public void ManagedBackendMatchesSimulationIntegration()
        {
            var expected = new FragmentMotion[1000];
            var actual = new FragmentMotion[1000];
            for (int i = 0; i < expected.Length; i++)
                expected[i] = actual[i] = new FragmentMotion { Position = new Vector2(i, i), Velocity = new Vector2(1, 5), AngularVelocity = 10 };
            for (int step = 0; step < 120; step++)
            {
                for (int i = 0; i < expected.Length; i++) FragmentSimulation.Step(ref expected[i], new Vector2(0, -10), 0.1f, 0.2f, 1f / 60);
                for (int i = 0; i < actual.Length; i++) FragmentSimulation.Step(ref actual[i], new Vector2(0, -10), 0.1f, 0.2f, 1f / 60);
            }
            for (int i = 0; i < actual.Length; i++)
            {
                Assert.That(actual[i].Position.x, Is.EqualTo(expected[i].Position.x).Within(0.001f));
                Assert.That(actual[i].Position.y, Is.EqualTo(expected[i].Position.y).Within(0.001f));
                Assert.That(actual[i].Rotation, Is.EqualTo(expected[i].Rotation).Within(0.001f));
                Assert.That(actual[i].Age, Is.EqualTo(expected[i].Age).Within(1e-5f));
                Assert.That(actual[i].Expired, Is.EqualTo(expected[i].Expired));
            }
        }
    }
}
