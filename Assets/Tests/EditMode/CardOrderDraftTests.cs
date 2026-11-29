using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class CardOrderDraftTests
    {
        [Test]
        public void NewDraft_IsIdentityOrder()
        {
            CardOrderDraft draft = new CardOrderDraft(
                new[] { CardKind.Person, CardKind.Statue, CardKind.Corpse });

            CollectionAssert.AreEqual(new[] { 0, 1, 2 }, draft.Order);
            Assert.AreEqual(CardKind.Person, draft.CardAtSlot(0));
            Assert.AreEqual(CardKind.Statue, draft.CardAtSlot(1));
            Assert.AreEqual(CardKind.Corpse, draft.CardAtSlot(2));
            Assert.IsTrue(draft.IsValid());
        }

        [Test]
        public void Swap_UpdatesSlotsAndOrder()
        {
            CardOrderDraft draft = new CardOrderDraft(
                new[] { CardKind.Person, CardKind.Statue, CardKind.Corpse });

            draft.Swap(0, 2);

            CollectionAssert.AreEqual(new[] { 2, 1, 0 }, draft.Order);
            Assert.AreEqual(CardKind.Corpse, draft.CardAtSlot(0));
            Assert.AreEqual(CardKind.Person, draft.CardAtSlot(2));
            Assert.IsTrue(draft.IsValid());
        }

        [Test]
        public void Reset_RestoresIdentityOrder()
        {
            CardOrderDraft draft = new CardOrderDraft(
                new[] { CardKind.Person, CardKind.Statue, CardKind.Corpse });
            draft.Swap(0, 1);
            draft.Reset();

            CollectionAssert.AreEqual(new[] { 0, 1, 2 }, draft.Order);
        }

        [Test]
        public void BattleOrder_ValidatesPermutations()
        {
            Assert.IsTrue(BattleOrder.IsValid(new[] { 0, 1, 2 }, 3));
            Assert.IsFalse(BattleOrder.IsValid(new[] { 0, 0, 1 }, 3));
            Assert.IsFalse(BattleOrder.IsValid(new[] { 0, 1 }, 3));
            Assert.IsFalse(BattleOrder.IsValid(new[] { 0, 1, 3 }, 3));
            Assert.IsFalse(BattleOrder.IsValid(null, 3));
        }

        [Test]
        public void BattleOrder_EnumeratesAllPermutations()
        {
            Assert.AreEqual(6, BattleOrder.EnumeratePermutations(3).Count);
            Assert.AreEqual(2, BattleOrder.EnumeratePermutations(2).Count);
        }
    }
}
