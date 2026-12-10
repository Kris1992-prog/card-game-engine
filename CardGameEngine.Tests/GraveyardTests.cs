using System.Collections.Generic;
using Xunit;
using CardGameEngine;

namespace CardGameEngine.Tests
{
    public class GraveyardTests
    {
        [Fact]
        public void AttackCreature_WhenDefenderIsDestroyed_SendsDefenderToOpponentGraveyard()
        {
            var attacker = new Card(1, "Assalitore", 2, 3, 4, "Creature", hasCharge: true);
            var defender = new Card(2, "Difensore", 2, 1, 2, "Creature");

            var p1 = new Player("Bot 1", 20, new List<Card>());
            var p2 = new Player("Bot 2", 20, new List<Card>());

            p1.Hand.Add(attacker);
            p2.Board.Add(defender);

            var game = new GameManager(p1, p2);
            game.StartGame();
            p1.CurrentMana = 2;

            Assert.True(game.PlayCard(attacker));
            game.AttackCreature(attacker, defender);

            Assert.Empty(p2.Board);
            Assert.Contains(defender, p2.Graveyard);
            Assert.Single(p1.Board);
            Assert.Equal(3, attacker.CurrentDefense); // 4 - 1 = 3, sopravvive
            Assert.Empty(p1.Graveyard);
        }

        [Fact]
        public void AttackCreature_WhenBothDestroyEachOther_SendsBothToTheirOwnGraveyards()
        {
            var attacker = new Card(1, "Spadaccino", 2, 3, 2, "Creature", hasCharge: true);
            var defender = new Card(2, "Berserker", 2, 3, 2, "Creature");

            var p1 = new Player("Bot 1", 20, new List<Card>());
            var p2 = new Player("Bot 2", 20, new List<Card>());

            p1.Hand.Add(attacker);
            p2.Board.Add(defender);

            var game = new GameManager(p1, p2);
            game.StartGame();
            p1.CurrentMana = 2;

            Assert.True(game.PlayCard(attacker));
            game.AttackCreature(attacker, defender);

            Assert.Empty(p1.Board);
            Assert.Empty(p2.Board);
            Assert.Contains(attacker, p1.Graveyard);
            Assert.Contains(defender, p2.Graveyard);
        }

        [Fact]
        public void CastSpell_ResolvedSpellAndDestroyedCreature_GoToProperGraveyards()
        {
            var spell = new Card(10, "Dardo di Fuoco", 2, 0, 0, "Spell",
                spellEffect: SpellEffectType.DamageTargetCreature, effectValue: 4);
            var target = new Card(11, "Golem", 3, 2, 3, "Creature");

            var p1 = new Player("Bot 1", 20, new List<Card>());
            var p2 = new Player("Bot 2", 20, new List<Card>());

            p1.Hand.Add(spell);
            p2.Board.Add(target);

            var game = new GameManager(p1, p2);
            game.StartGame();
            p1.CurrentMana = 2;

            bool casted = game.CastSpell(spell, target);

            Assert.True(casted);
            Assert.DoesNotContain(spell, p1.Hand);
            Assert.Contains(spell, p1.Graveyard);
            Assert.DoesNotContain(target, p2.Board);
            Assert.Contains(target, p2.Graveyard);
        }
    }
}