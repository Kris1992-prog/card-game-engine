using System.Collections.Generic;
using Xunit;
using CardGameEngine;

namespace CardGameEngine.Tests
{
    public class GameManagerTests
    {
        [Fact]
        public void StartGame_InitializesTurnOneForPlayer1()
        {
            var p1 = new Player("Kris", 20, new List<Card> { new Card(1, "Goblin", 1, 2, 1) });
            var p2 = new Player("Nemico", 20, new List<Card> { new Card(2, "Orco", 2, 2, 3) });
            var game = new GameManager(p1, p2);

            game.StartGame();

            Assert.Equal(1, game.TurnNumber);
            Assert.Equal(p1, game.CurrentPlayer);
            Assert.Equal(1, p1.MaxMana);
            Assert.Single(p1.Hand);
            Assert.False(game.IsGameOver);
        }

        [Fact]
        public void NextTurn_SwitchesActivePlayerAndResetsAttackFlags()
        {
            var p1 = new Player("Kris", 20, new List<Card> { new Card(1, "Goblin", 1, 2, 1) });
            var p2 = new Player("Nemico", 20, new List<Card> { new Card(2, "Orco", 2, 2, 3) });
            var game = new GameManager(p1, p2);

            game.StartGame();
            var knight = new Card(10, "Cavaliere", 4, 4, 5, hasCharge: true);
            p1.Board.Add(knight);
            Assert.True(knight.CanAttack);

            game.NextTurn();

            Assert.Equal(2, game.TurnNumber);
            Assert.Equal(p2, game.CurrentPlayer);
            Assert.False(knight.CanAttack);
            Assert.Equal(1, p2.MaxMana);
        }

        [Fact]
        public void AttackDirectly_WhenOpponentHpDropsToZero_SetsWinnerAndEndsGame()
        {
            var p1 = new Player("Kris", 20, new List<Card> { new Card(1, "Goblin", 1, 2, 1) });
            var p2 = new Player("Nemico", 4, new List<Card> { new Card(2, "Orco", 2, 2, 3) });
            var game = new GameManager(p1, p2);

            game.StartGame();
            var knight = new Card(10, "Cavaliere", 4, 4, 5, hasCharge: true);
            p1.Board.Add(knight);

            game.AttackDirectly(knight);

            Assert.True(game.IsGameOver);
            Assert.Equal(p1, game.Winner);
            Assert.Equal(0, p2.Hp);
        }

        [Fact]
        public void NextTurn_WhenGameIsOver_BlocksFurtherTurns()
        {
            var p1 = new Player("Kris", 20, new List<Card> { new Card(1, "Goblin", 1, 2, 1) });
            var p2 = new Player("Nemico", 3, new List<Card> { new Card(2, "Orco", 2, 2, 3) });
            var game = new GameManager(p1, p2);

            game.StartGame();
            var knight = new Card(10, "Cavaliere", 4, 4, 5, hasCharge: true);
            p1.Board.Add(knight);
            game.AttackDirectly(knight);

            int turnAtEnd = game.TurnNumber;
            game.NextTurn();

            Assert.Equal(turnAtEnd, game.TurnNumber);
            Assert.Equal(p1, game.CurrentPlayer);
        }

        [Fact]
        public void StartTurn_FatigueDamageLethal_DeclaresOpponentWinner()
        {
            // Player1 ha mazzo vuoto e 2 HP -> alla pesca subisce 2 danni da Fatigue e perde
            var p1 = new Player("Kris", 2, new List<Card>());
            var p2 = new Player("Nemico", 20, new List<Card> { new Card(2, "Orco", 2, 2, 3) });
            var game = new GameManager(p1, p2);

            game.StartGame();

            Assert.True(game.IsGameOver);
            Assert.Equal(p2, game.Winner);
            Assert.Equal(0, p1.Hp);
        }
    }
}