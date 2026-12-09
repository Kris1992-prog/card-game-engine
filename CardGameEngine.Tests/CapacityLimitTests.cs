using System.Collections.Generic;
using Xunit;
using CardGameEngine;

namespace CardGameEngine.Tests
{
    public class CapacityLimitTests
    {
        [Fact]
        public void StartTurn_WhenHandIsFull_BurnsDrawnCardInsteadOfExceedingMaxHandSize()
        {
            var drawnCard = new Card(99, "Carta Bruciata", 1, 1, 1);
            var p1 = new Player("Kris", 20, new List<Card> { drawnCard });
            var p2 = new Player("Nemico", 20, new List<Card>());

            for (int i = 0; i < Player.MaxHandSize; i++)
            {
                p1.Hand.Add(new Card(i + 1, $"Carta {i + 1}", 1, 1, 1));
            }

            var game = new GameManager(p1, p2);
            game.StartGame();

            Assert.Equal(Player.MaxHandSize, p1.Hand.Count);
            Assert.DoesNotContain(drawnCard, p1.Hand);
        }

        [Fact]
        public void CastSpell_DrawCardsWhenHandNearFull_StopsAtMaxHandSizeAndBurnsOverflow()
        {
            var drawSpell = new Card(7, "Intuizione Arcana", 3, 0, 0, "Spell", spellEffect: SpellEffectType.DrawCards, effectValue: 2);
            var keepCard = new Card(101, "Carta Tenuta", 1, 2, 2);
            var burnCard = new Card(102, "Carta Bruciata", 1, 2, 2);
            var p1 = new Player("Kris", 20, new List<Card> { keepCard, burnCard });
            var p2 = new Player("Nemico", 20, new List<Card>());

            // 9 carte in mano + 1 magia = 10 carte totali prima del lancio
            for (int i = 0; i < Player.MaxHandSize - 1; i++)
            {
                p1.Hand.Add(new Card(i + 1, $"Carta {i + 1}", 1, 1, 1));
            }
            p1.Hand.Add(drawSpell);

            var game = new GameManager(p1, p2);
            game.StartGame(); // Pesca 1 carta -> mano a 10
            p1.CurrentMana = 3;

            bool result = game.CastSpell(drawSpell);

            // -1 magia giocata + 2 pescate (1 tenuta, 1 bruciata) => mano a 10
            Assert.True(result);
            Assert.Equal(Player.MaxHandSize, p1.Hand.Count);
        }

        [Fact]
        public void PlayCard_WhenBoardIsFull_BlocksCreatureSummonAndKeepsCardInHand()
        {
            var extraCreature = new Card(50, "Drago Extra", 2, 5, 5);
            var p1 = new Player("Kris", 20, new List<Card>());
            var p2 = new Player("Nemico", 20, new List<Card>());

            for (int i = 0; i < Player.MaxBoardSize; i++)
            {
                p1.Board.Add(new Card(i + 1, $"Creazione {i + 1}", 1, 1, 1));
            }
            p1.Hand.Add(extraCreature);

            var game = new GameManager(p1, p2);
            game.StartGame();
            p1.CurrentMana = 5;

            bool result = game.PlayCard(extraCreature);

            Assert.False(result);
            Assert.Equal(Player.MaxBoardSize, p1.Board.Count);
            Assert.Contains(extraCreature, p1.Hand);
            Assert.Equal(5, p1.CurrentMana);
        }
    }
}