using System;

namespace CardGameEngine
{
    public class GameManager
    {
        public Player Player1 { get; }
        public Player Player2 { get; }
        public Player CurrentPlayer { get; private set; }
        public Player OpponentPlayer => CurrentPlayer == Player1 ? Player2 : Player1;
        public int TurnNumber { get; private set; }
        public bool IsGameOver { get; private set; }
        public Player? Winner { get; private set; }

        public GameManager(Player player1, Player player2)
        {
            Player1 = player1 ?? throw new ArgumentNullException(nameof(player1));
            Player2 = player2 ?? throw new ArgumentNullException(nameof(player2));
            CurrentPlayer = Player1;
            TurnNumber = 0;
            IsGameOver = false;
            Winner = null;
        }

        public void StartGame()
        {
            if (IsGameOver)
            {
                return;
            }

            TurnNumber = 1;
            CurrentPlayer = Player1;
            Console.WriteLine($"=== INIZIO PARTITA: {Player1.Name} vs {Player2.Name} ===");
            CurrentPlayer.StartTurn();
            CheckVictoryCondition();
        }

        public bool PlayCard(Card card)
        {
            if (EnsureGameActive())
            {
                return false;
            }

            return CurrentPlayer.PlayCard(card);
        }

        public bool CastSpell(Card spell, Card? targetCreature = null)
        {
            if (EnsureGameActive())
            {
                return false;
            }

            bool casted = CurrentPlayer.CastSpell(spell, OpponentPlayer, targetCreature);
            if (casted)
            {
                CheckVictoryCondition();
            }

            return casted;
        }

        public void AttackCreature(Card attacker, Card target)
        {
            if (EnsureGameActive())
            {
                return;
            }

            CurrentPlayer.AttackCreature(attacker, target, OpponentPlayer);
            CheckVictoryCondition();
        }

        public void AttackDirectly(Card attacker)
        {
            if (EnsureGameActive())
            {
                return;
            }

            CurrentPlayer.AttackDirectly(attacker, OpponentPlayer);
            CheckVictoryCondition();
        }

        public void NextTurn()
        {
            if (EnsureGameActive())
            {
                return;
            }

            CurrentPlayer.EndTurn();

            // Scambio giocatore attivo
            CurrentPlayer = OpponentPlayer;
            TurnNumber++;

            Console.WriteLine($"\n=== TURNO {TurnNumber} ===");
            CurrentPlayer.StartTurn();
            CheckVictoryCondition();
        }

        public bool CheckVictoryCondition()
        {
            if (IsGameOver)
            {
                return true;
            }

            if (Player1.Hp <= 0 && Player2.Hp <= 0)
            {
                IsGameOver = true;
                Winner = null;
                Console.WriteLine("\n=== PAREGGIO! Entrambi i giocatori hanno esaurito gli HP! ===");
                return true;
            }

            if (Player2.Hp <= 0)
            {
                IsGameOver = true;
                Winner = Player1;
                Console.WriteLine($"\n=== VITTORIA! {Player1.Name} vince la partita contro {Player2.Name}! ===");
                return true;
            }

            if (Player1.Hp <= 0)
            {
                IsGameOver = true;
                Winner = Player2;
                Console.WriteLine($"\n=== VITTORIA! {Player2.Name} vince la partita contro {Player1.Name}! ===");
                return true;
            }

            return false;
        }

        private bool EnsureGameActive()
        {
            if (!IsGameOver)
            {
                return false;
            }

            Console.WriteLine("[ERRORE] La partita è già terminata: nessuna ulteriore azione consentita.");
            return true;
        }
    }
}