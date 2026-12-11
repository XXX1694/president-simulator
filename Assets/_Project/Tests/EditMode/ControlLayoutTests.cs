using System;
using System.Linq;
using NUnit.Framework;
using PresidentSimulator.Controls;

namespace PresidentSimulator.Tests
{
    public sealed class ControlLayoutTests
    {
        [Test]
        public void Defaults_HaveNoConflicts()
        {
            Assert.That(KeyLayout.Defaults().Conflicts(), Is.Empty);
        }

        [Test]
        public void Catalog_HasOneRebindableBindingPerListedAction()
        {
            var rebindable = ControlCatalog.Rebindable;

            Assert.That(rebindable.Distinct().Count(), Is.EqualTo(rebindable.Count));
            Assert.That(rebindable, Has.No.Member(ControlAction.Menu));
            Assert.That(rebindable, Has.No.Member(ControlAction.Confirm));
            Assert.That(ControlCatalog.All.Select(binding => binding.Id).Distinct().Count(), Is.EqualTo(ControlCatalog.All.Count));
        }

        [Test]
        public void EveryAction_HasRussianTitleAndBinding()
        {
            foreach (ControlAction action in Enum.GetValues(typeof(ControlAction)))
            {
                Assert.That(ControlCatalog.Title(action), Is.Not.EqualTo(action.ToString()), action.ToString());
                Assert.That(ControlCatalog.Primary(action), Is.Not.Null, action.ToString());
            }
        }

        [Test]
        public void Defaults_DockUsesDigitsAndChoicesShareThemInOtherScope()
        {
            var layout = KeyLayout.Defaults();

            Assert.That(layout.PathOf(ControlAction.Policy), Is.EqualTo("<Keyboard>/digit1"));
            Assert.That(layout.PathOf(ControlAction.Intel), Is.EqualTo("<Keyboard>/digit7"));
            Assert.That(layout.PathOf(ControlAction.Choice1), Is.EqualTo("<Keyboard>/digit1"));
            Assert.That(layout.PathOf(ControlAction.EndTurn), Is.EqualTo("<Keyboard>/space"));
            Assert.That(layout.PathOf(ControlAction.Home), Is.Not.EqualTo(layout.PathOf(ControlAction.EndTurn)));
        }

        [Test]
        public void Assign_FreeKey_Assigns()
        {
            var layout = KeyLayout.Defaults();

            var result = layout.Assign(ControlAction.Journal, "<Keyboard>/k");

            Assert.That(result.Status, Is.EqualTo(KeyAssignStatus.Assigned));
            Assert.That(layout.PathOf(ControlAction.Journal), Is.EqualTo("<Keyboard>/k"));
            Assert.That(layout.IsDefault(ControlAction.Journal), Is.False);
        }

        [Test]
        public void Assign_SameKey_IsUnchanged()
        {
            var layout = KeyLayout.Defaults();

            Assert.That(layout.Assign(ControlAction.Journal, "<Keyboard>/J").Status, Is.EqualTo(KeyAssignStatus.Unchanged));
        }

        [Test]
        public void Assign_KeyOfAnotherMapAction_SwapsKeys()
        {
            var layout = KeyLayout.Defaults();

            var result = layout.Assign(ControlAction.Journal, "<Keyboard>/n");

            Assert.That(result.Status, Is.EqualTo(KeyAssignStatus.Swapped));
            Assert.That(result.Other, Is.EqualTo(ControlAction.Alerts));
            Assert.That(result.OtherPath, Is.EqualTo("<Keyboard>/j"));
            Assert.That(layout.PathOf(ControlAction.Journal), Is.EqualTo("<Keyboard>/n"));
            Assert.That(layout.PathOf(ControlAction.Alerts), Is.EqualTo("<Keyboard>/j"));
            Assert.That(layout.Conflicts(), Is.Empty);
        }

        [Test]
        public void Assign_DigitToMapAction_SwapsWithDockNotWithChoice()
        {
            var layout = KeyLayout.Defaults();

            var result = layout.Assign(ControlAction.Journal, "<Keyboard>/digit1");

            Assert.That(result.Other, Is.EqualTo(ControlAction.Policy));
            Assert.That(layout.PathOf(ControlAction.Choice1), Is.EqualTo("<Keyboard>/digit1"));
            Assert.That(layout.Conflicts(), Is.Empty);
        }

        [Test]
        public void Assign_ChoiceToDockKey_IsAllowedBecauseScopesDiffer()
        {
            var layout = KeyLayout.Defaults();

            var result = layout.Assign(ControlAction.Choice1, "<Keyboard>/j");

            Assert.That(result.Status, Is.EqualTo(KeyAssignStatus.Assigned));
            Assert.That(layout.Conflicts(), Is.Empty);
        }

        [TestCase(ControlAction.Journal, "<Keyboard>/enter", ControlAction.Confirm)]
        [TestCase(ControlAction.Choice2, "<Keyboard>/escape", ControlAction.Menu)]
        [TestCase(ControlAction.Journal, "<Keyboard>/upArrow", ControlAction.PanUp)]
        [TestCase(ControlAction.Choice1, "<Keyboard>/numpad2", ControlAction.Choice2)]
        public void Assign_KeyOfFixedBinding_IsRejected(ControlAction action, string path, ControlAction holder)
        {
            var layout = KeyLayout.Defaults();

            var result = layout.Assign(action, path);

            Assert.That(result.Status, Is.EqualTo(KeyAssignStatus.Rejected));
            Assert.That(result.Other, Is.EqualTo(holder));
            Assert.That(layout.IsDefault(action), Is.True);
        }

        [Test]
        public void Assign_FixedAction_IsRejected()
        {
            var layout = KeyLayout.Defaults();

            Assert.That(layout.Assign(ControlAction.Menu, "<Keyboard>/k").Status, Is.EqualTo(KeyAssignStatus.Rejected));
            Assert.That(layout.PathOf(ControlAction.Menu), Is.EqualTo("<Keyboard>/escape"));
        }

        [Test]
        public void Assign_OwnFixedSecondaryKey_IsAllowed()
        {
            var layout = KeyLayout.Defaults();

            Assert.That(layout.Assign(ControlAction.PanUp, "<Keyboard>/upArrow").Status, Is.EqualTo(KeyAssignStatus.Assigned));
            Assert.That(layout.Conflicts(), Is.Empty);
        }

        [Test]
        public void ChoiceIndex_MapsChoicesOnly()
        {
            Assert.That(ControlCatalog.ChoiceIndex(ControlAction.Choice1), Is.EqualTo(0));
            Assert.That(ControlCatalog.ChoiceIndex(ControlAction.Choice4), Is.EqualTo(3));
            Assert.That(ControlCatalog.ChoiceIndex(ControlAction.Policy), Is.EqualTo(-1));
        }

        [TestCase("<Keyboard>/space", "Пробел")]
        [TestCase("<Keyboard>/digit3", "3")]
        [TestCase("<Keyboard>/numpad2", "Num 2")]
        [TestCase("<Keyboard>/numpadPlus", "Num +")]
        [TestCase("<Keyboard>/j", "J")]
        [TestCase("<Keyboard>/escape", "Esc")]
        [TestCase("<Keyboard>/upArrow", "Вверх")]
        [TestCase("<Keyboard>/f5", "F5")]
        [TestCase("", "")]
        public void KeyNames_AreShortAndReadable(string path, string expected)
        {
            Assert.That(KeyNames.Display(path), Is.EqualTo(expected));
        }

        [Test]
        public void KeyHint_AppendsDimKeyOrKeepsTitle()
        {
            Assert.That(KeyHint.Compose("Журнал", "J"), Does.StartWith("Журнал").And.EndWith("J"));
            Assert.That(KeyHint.Compose("Журнал", "J"), Does.Contain("<size="));
            Assert.That(KeyHint.Compose("Журнал", string.Empty), Is.EqualTo("Журнал"));
            Assert.That(KeyHint.ComposeStacked("Следующий месяц", "Пробел"), Does.StartWith("Следующий месяц\n").And.EndWith("Пробел"));
            Assert.That(KeyHint.ComposeStacked("Следующий месяц", string.Empty), Is.EqualTo("Следующий месяц"));
        }

        [Test]
        public void CooldownGate_BlocksSecondPressInsideWindow()
        {
            var gate = new CooldownGate(0.35f);

            Assert.That(gate.TryPass(10f), Is.True);
            Assert.That(gate.TryPass(10.2f), Is.False);
            Assert.That(gate.TryPass(10.36f), Is.True);
        }
    }
}
