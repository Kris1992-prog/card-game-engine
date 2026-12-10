using System;
using System.Collections.Generic;

namespace CardGameEngine
{
    public class SimulationResult
    {
        public int TotalGames { get; init; }
        public int Player1Wins { get; init; }
        public int Player2Wins { get; init; }
        public int DrawsOrMaxTurnReached { get; init; }
        public double AverageTurns { get; init; }
    }

    public class MatchSimulator
    {
        private readonly SimpleBot _bot = new SimpleBot();

        public SimulationResult RunSimulation(
            int gamesCount,
            Func<List<Card>> deck1Factory,
            Func<List<Card>> deck2Factory,
            int initialHp = 20,
            int maxTurnsPerGame = 100)
        {
            if (gamesCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(gamesCount), "Il numero di partite deve essere maggiore di zero.");
            }

            int p1Wins = 0;
            int p2Wins = 0;
            int draws = 0;
            int totalTurnsSum = 0;

            for (int i = 0; i < gamesCount; i++)
            {
                var p1 = new Player("Bot 1", initialHp, deck1Factory());
                var p2 = new Player("Bot 2", initialHp, deck2Factory());
                var game = new GameManager(p1, p2);

                game.StartGame();

                while (!game.IsGameOver && game.TurnNumber < maxTurnsPerGame)
                {
                    _bot.PlayTurn(game);
                    if (!game.IsGameOver)
                    {
                        game.NextTurn();
                    }
                }

                totalTurnsSum += game.TurnNumber;

                if (!game.IsGameOver)
                {
                    draws++;
                }
                else if (game.Winner == p1)
                {
                    p1Wins++;
                }
                else if (game.Winner == p2)
                {
                    p2Wins++;
                }
                else
                {
                    draws++;
                }
            }

            return new SimulationResult
            {
                TotalGames = gamesCount,
                Player1Wins = p1Wins,
                Player2Wins = p2Wins,
                DrawsOrMaxTurnReached = draws,
                AverageTurns = (double)totalTurnsSum / gamesCount
            };
        }
    }
}