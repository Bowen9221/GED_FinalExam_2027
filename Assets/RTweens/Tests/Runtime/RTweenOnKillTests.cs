using NUnit.Framework;
using UnityEngine;

namespace RG.Tweening.Tests
{
    /// <summary>
    /// The <c>OnKill</c> lifecycle callback: it must fire exactly once when a tween is removed without finishing,
    /// and never when the tween completed.
    /// </summary>
    /// <remarks>
    /// Stepping is manual so the moment a tween is killed is fully under the test's control.
    /// </remarks>
    public class RTweenOnKillTests : TweenTestBase
    {
        GameObject NewTarget(string name)
        {
            GameObject go = new GameObject(name);
            go.hideFlags = HideFlags.HideAndDontSave;
            return go;
        }

        [SetUp]
        public void SetUpManual()
        {
            RTweenConfig.ManualUpdate = true;
        }

        [TearDown]
        public void TearDownManual()
        {
            Assert.That(RTween.ActiveTweenCount, Is.EqualTo(0), "the test left tweens running");
            RTween.KillAll();
            RTweenConfig.ManualUpdate = false;
        }

        // ---------------------------------------------------------------- killed

        [Test]
        public void OnKill_FiresWhenATweenIsKilledExplicitly()
        {
            GameObject target = NewTarget("OnKillExplicit");
            int kills = 0;
            int completions = 0;

            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f)
                .OnKill(() => kills++)
                .OnComplete(() => completions++);

            RTween.Tick(0.25f);
            tween.Kill();

            Assert.That(kills, Is.EqualTo(1), "the kill callback did not fire");
            Assert.That(completions, Is.EqualTo(0), "a killed tween must not report completion");
        }

        [Test]
        public void OnKill_FiresWhenKilledByTarget()
        {
            GameObject a = NewTarget("OnKillByTargetA");
            GameObject b = NewTarget("OnKillByTargetB");
            int aKills = 0;
            int bKills = 0;

            RTween.Move(a.transform, Vector3.up, 1f).OnKill(() => aKills++);
            RTween.Move(b.transform, Vector3.up, 1f).OnKill(() => bKills++);

            RTween.Kill(a.transform);

            Assert.That(aKills, Is.EqualTo(1));
            Assert.That(bKills, Is.EqualTo(0), "killing one target reported a kill for another");
            Assert.That(RTween.GetTweenCount(b.transform), Is.EqualTo(1));

            RTween.KillAll();
        }

        [Test]
        public void OnKill_FiresOncePerTweenForKillAll()
        {
            GameObject a = NewTarget("OnKillAllA");
            GameObject b = NewTarget("OnKillAllB");
            int kills = 0;

            RTween.Move(a.transform, Vector3.up, 1f).OnKill(() => kills++);
            RTween.Move(b.transform, Vector3.up, 1f).OnKill(() => kills++);
            RTween.DelayedCall(1f, () => { }).OnKill(() => kills++);

            RTween.KillAll();

            Assert.That(kills, Is.EqualTo(3), "KillAll did not report every tween");
        }

        [Test]
        public void OnKill_FiresWhenTheTargetIsDestroyed()
        {
            GameObject target = NewTarget("OnKillDestroyed");
            int kills = 0;

            RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f).OnKill(() => kills++);

            UnityEngine.Object.DestroyImmediate(target);
            Assert.That(kills, Is.EqualTo(0), "the kill ran before the engine noticed the destroyed target");

            RTween.Tick(0.1f);
            Assert.That(kills, Is.EqualTo(1), "a tween whose target was destroyed must report a kill");
        }

        [Test]
        public void OnKill_FiresForEverySequenceChild()
        {
            GameObject target = NewTarget("OnKillSequence");
            int kills = 0;

            TweenHandle sequence = RTween.Sequence()
                .Add(RTween.Move(target.transform, Vector3.zero, new Vector3(1f, 0f, 0f), 0.2f).OnKill(() => kills++))
                .Add(RTween.Move(target.transform, new Vector3(1f, 0f, 0f), Vector3.zero, 0.2f).OnKill(() => kills++))
                .Play();

            RTween.Tick(0.1f);
            sequence.Kill();

            Assert.That(kills, Is.EqualTo(2), "both sequence children should report a kill");
        }

        [Test]
        public void OnKill_FiresAtMostOnce()
        {
            GameObject target = NewTarget("OnKillOnce");
            int kills = 0;

            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f).OnKill(() => kills++);

            tween.Kill();
            tween.Kill(); // already gone
            RTween.KillAll();

            Assert.That(kills, Is.EqualTo(1), "the kill callback ran twice");
        }

        // ---------------------------------------------------------------- not killed

        [Test]
        public void OnKill_DoesNotFireWhenTheTweenCompletes()
        {
            GameObject target = NewTarget("OnKillComplete");
            int kills = 0;
            int completions = 0;

            RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f)
                .OnKill(() => kills++)
                .OnComplete(() => completions++);

            RTween.Tick(1f);
            RTween.Tick(1f);

            Assert.That(completions, Is.EqualTo(1));
            Assert.That(kills, Is.EqualTo(0), "a completed tween must not report a kill");
        }

        [Test]
        public void OnKill_DoesNotFireWhenTheTweenIsKilledWithComplete()
        {
            GameObject target = NewTarget("OnKillCompleteFlag");
            int kills = 0;
            int completions = 0;

            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f)
                .OnKill(() => kills++)
                .OnComplete(() => completions++);

            tween.Kill(true);

            Assert.That(completions, Is.EqualTo(1));
            Assert.That(kills, Is.EqualTo(0), "Kill(true) completes the tween, so it must not report a kill");
        }

        [Test]
        public void OnKill_DoesNotFireWhileTheTweenKeepsRunning()
        {
            GameObject target = NewTarget("OnKillRunning");
            int kills = 0;

            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f).OnKill(() => kills++);

            RTween.Tick(0.5f);
            Assert.That(kills, Is.EqualTo(0), "the kill callback fired while the tween was still running");

            tween.Kill();
            Assert.That(kills, Is.EqualTo(1));
        }
    }
}
