using System.Collections.Generic;
using Xunit;
using Xunit.Abstractions;
using CardGameEngine;

namespace CardGameEngine.Tests
{
    public class SimulationTests
    {
        private readonly ITestOutputHelper _output;

        public SimulationTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public void RunSimulation_100GamesWithCatalogDecks_CompletesAllMatchesWithoutHanging()
        {
            var simulator = new MatchSimulator();

            SimulationResult result = simulator.RunSimulation(
                gamesCount: 100,
                deck1Factory: () => CardCatalogLoader.LoadFromFile(),
                deck2Factory: () => CardCatalogLoader.LoadFromFile(),
                initialHp: 20,
                maxTurnsPerGame: 100
            );

            _output.WriteLine($"Partite simulate: {result.TotalGames}");
            _output.WriteLine($"Vittorie Bot 1: {result.Player1Wins}");
            _output.WriteLine($"Vittorie Bot 2: {result.Player2Wins}");
            _output.WriteLine($"Pareggi / Limite turni: {result.DrawsOrMaxTurnReached}");
            _output.WriteLine($"Media turni per partita: {result.AverageTurns:F2}");
            _output.WriteLine($"Media carte nel cimitero a partita: {result.AverageGraveyardCardsPerGame:F2}");

            Assert.Equal(100, result.TotalGames);
            Assert.Equal(100, result.Player1Wins + result.Player2Wins + result.DrawsOrMaxTurnReached);
            Assert.True(result.Player1Wins + result.Player2Wins > 0, "Almeno una partita deve concludersi con un vincitore.");
            Assert.True(result.AverageTurns > 1 && result.AverageTurns <= 100);
            Assert.True(result.AverageGraveyardCardsPerGame >= 0);
        }

        [Fact]
        public void SimpleBot_PlayTurn_RespectsTauntAndBoardLimits()
        {
            var tauntDefender = new Card(1, "Guardiano", 2, 1, 5, "Creature", hasTaunt: true);
            var normalDefender = new Card(2, "Soldato", 2, 2, 2, "Creature", hasTaunt: false);
            var attacker = new Card(3, "Cavaliere", 3, 3, 4, "Creature", hasCharge: true);

            var p1 = new Player("Bot 1", 20, new List<Card>());
            var p2 = new Player("Bot 2", 20, new List<Card>());

            p1.Hand.Add(attacker);
            p2.Board.Add(normalDefender);
            p2.Board.Add(tauntDefender);

            var game = new GameManager(p1, p2);
            game.StartGame();
            p1.CurrentMana = 3;

            var bot = new SimpleBot();
            bot.PlayTurn(game);

            // Il bot deve aver evocato Cavaliere e attaccato obbligatoriamente il Guardiano con Provocazione
            Assert.Single(p1.Board);
            Assert.Equal(2, tauntDefender.CurrentDefense); // 5 - 3 = 2
            Assert.Equal(2, normalDefender.CurrentDefense); // Intatto
            Assert.Equal(20, p2.Hp);
        }
    }
}