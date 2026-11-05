using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class DecisionGateTests
    {
        [Test]
        public void SettlesExactlyOnce()
        {
            DecisionGate gate = new DecisionGate();
            int epoch = gate.Begin();

            Assert.IsTrue(gate.IsCurrent(epoch));
            Assert.IsTrue(gate.TrySettle(epoch));
            Assert.IsFalse(gate.IsCurrent(epoch));
            Assert.IsFalse(gate.TrySettle(epoch));
        }

        [Test]
        public void RejectsStaleEpoch()
        {
            DecisionGate gate = new DecisionGate();
            int first = gate.Begin();
            int second = gate.Begin();

            Assert.IsFalse(gate.TrySettle(first));
            Assert.IsTrue(gate.IsCurrent(second));
            Assert.IsTrue(gate.TrySettle(second));
        }

        [Test]
        public void InvalidateRejectsInFlightDecision()
        {
            DecisionGate gate = new DecisionGate();
            int epoch = gate.Begin();

            gate.Invalidate();

            Assert.IsFalse(gate.IsCurrent(epoch));
            Assert.IsFalse(gate.TrySettle(epoch));
        }
    }
}
