using System.Collections.Generic;
using Xunit;
using CardGameEngine;

namespace CardGameEngine.Tests
{
    public class SpellTests
    {
        [Fact]
        public void CastSpell_DamageTargetCreature_DestroysCreatureAndSpendsMana()
        {
            var bolt = new Card(4, "Dardo Infuocato", 2, 0, 0, "Spell", spellEffect: SpellEffectType.DamageTargetCreature, effectValue: 3);
            var p1 = new Player("Kris", 20, new List<Card> { bolt });
            var orco = new Card(2, "Orco Guardiano", 3, 2, 3, hasTaunt: true);
            var p2 = new Player("Nemico", 20, new List<Card>());
            p2.Board.Add(orco);

            var game = new GameManager(p1, p2);
            game.StartGame();
            p1.CurrentMana = 2;

            bool result = game.CastSpell(bolt, orco);

            Assert.True(result);
            Assert.Equal(0, p1.CurrentMana);
            Assert.Empty(p1.Hand);
            Assert.Empty(p2.Board);
        }

        [Fact]
        public void CastSpell_DamageOpponentLethal_EndsGameAndDeclaresWinner()
        {
            var fireball = new Card(5, "Palla di Fuoco", 4, 0, 0, "Spell", spellEffect: SpellEffectType.DamageOpponent, effectValue: 4);
            var p1 = new Player("Kris", 20, new List<Card> { fireball });
            var p2 = new Player("Nemico", 4, new List<Card>());

            var game = new GameManager(p1, p2);
            game.StartGame();
            p1.CurrentMana = 4;

            bool result = game.CastSpell(fireball);

            Assert.True(result);
            Assert.True(game.IsGameOver);
            Assert.Equal(p1, game.Winner);
            Assert.Equal(0, p2.Hp);
        }

        [Fact]
        public void CastSpell_HealPlayer_DoesNotExceedMaxHp()
        {
            var heal = new Card(6, "Luce Curativa", 2, 0, 0, "Spell", spellEffect: SpellEffectType.HealPlayer, effectValue: 4);
            var p1 = new Player("Kris", 20, new List<Card> { heal });
            var p2 = new Player("Nemico", 20, new List<Card>());

            var game = new GameManager(p1, p2);
            game.StartGame();
            p1.Hp = 18;
            p1.CurrentMana = 2;

            bool result = game.CastSpell(heal);

            Assert.True(result);
            Assert.Equal(20, p1.Hp);
        }

        [Fact]
        public void CastSpell_DrawCards_DrawsExpectedAmount()
        {
            var drawSpell = new Card(7, "Intuizione Arcana", 3, 0, 0, "Spell", spellEffect: SpellEffectType.DrawCards, effectValue: 2);
            var c1 = new Card(1, "Goblin", 1, 2, 1);
            var c2 = new Card(2, "Orco", 2, 2, 3);
            var c3 = new Card(3, "Arciere", 2, 3, 2);
            var p1 = new Player("Kris", 20, new List<Card> { c1, c2, c3 });
            var p2 = new Player("Nemico", 20, new List<Card>());

            var game = new GameManager(p1, p2);
            game.StartGame(); // Pesca 1 carta dal mazzo (ne restano 2 in PlayerDeck)
            p1.Hand.Add(drawSpell);
            p1.CurrentMana = 3;

            int handBefore = p1.Hand.Count;
            bool result = game.CastSpell(drawSpell);

            Assert.True(result);
            // -1 per aver giocato la magia, +2 carte pescate = +1 carta netta in mano
            Assert.Equal(handBefore + 1, p1.Hand.Count);
        }

        [Fact]
        public void CastSpell_InsufficientMana_ReturnsFalseAndKeepsCardInHand()
        {
            var fireball = new Card(5, "Palla di Fuoco", 4, 0, 0, "Spell", spellEffect: SpellEffectType.DamageOpponent, effectValue: 4);
            var p1 = new Player("Kris", 20, new List<Card> { fireball });
            var p2 = new Player("Nemico", 20, new List<Card>());

            var game = new GameManager(p1, p2);
            game.StartGame(); // CurrentMana = 1

            bool result = game.CastSpell(fireball);

            Assert.False(result);
            Assert.Single(p1.Hand);
            Assert.Equal(20, p2.Hp);
        }
    }
}