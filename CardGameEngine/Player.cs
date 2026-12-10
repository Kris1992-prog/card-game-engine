using System;
using System.Collections.Generic;
using System.Linq;

namespace CardGameEngine
{
    public class Player
    {
        public const int MaxHandSize = 10;
        public const int MaxBoardSize = 7;

        public string Name { get; set; }
        public int Hp { get; set; }
        public int MaxHp { get; set; }
        public int MaxMana { get; set; }
        public int CurrentMana { get; set; }
        public Deck PlayerDeck { get; set; }
        public List<Card> Hand { get; set; }
        public List<Card> Board { get; set; }
        public List<Card> Graveyard { get; set; }
        public bool HasMulliganed { get; private set; }

        public Player(string name, int initialHp, List<Card> startingDeck)
        {
            Name = name;
            Hp = initialHp;
            MaxHp = initialHp;
            MaxMana = 0;
            CurrentMana = 0;
            PlayerDeck = new Deck(startingDeck);
            PlayerDeck.Shuffle();
            Hand = new List<Card>();
            Board = new List<Card>();
            Graveyard = new List<Card>();
            HasMulliganed = false;
        }

        // Pesca la mano iniziale prima del primo turno
        public void DrawStartingHand(int count = 3)
        {
            if (count <= 0)
            {
                return;
            }

            Console.WriteLine($"[MANO INIZIALE] {Name} pesca {count} carte iniziali:");
            for (int i = 0; i < count; i++)
            {
                if (Hand.Count >= MaxHandSize)
                {
                    break;
                }

                Card? drawnCard = PlayerDeck.DrawCard();
                if (drawnCard == null)
                {
                    break;
                }

                Hand.Add(drawnCard);
                Console.WriteLine($"-> {Name} riceve in mano iniziale: {drawnCard.Name}");
            }
        }

        // Sostituisce una sola volta le carte scelte dalla mano iniziale
        public bool Mulligan(IEnumerable<Card>? cardsToReplace)
        {
            if (HasMulliganed)
            {
                Console.WriteLine($"[ERRORE] {Name} ha già effettuato il mulligan iniziale.");
                return false;
            }

            HasMulliganed = true;

            if (cardsToReplace == null)
            {
                Console.WriteLine($"[MULLIGAN] {Name} mantiene tutta la mano iniziale.");
                return true;
            }

            List<Card> validReplacements = cardsToReplace
                .Where(c => c != null && Hand.Contains(c))
                .Distinct()
                .ToList();

            if (validReplacements.Count == 0)
            {
                Console.WriteLine($"[MULLIGAN] {Name} non sostituisce nessuna carta.");
                return true;
            }

            foreach (var card in validReplacements)
            {
                Hand.Remove(card);
            }

            int cardsToDraw = validReplacements.Count;
            int drawnCount = 0;

            // Pesca prima dal mazzo esistente così da non ripescare subito le carte appena scartate
            for (int i = 0; i < cardsToDraw; i++)
            {
                Card? replacement = PlayerDeck.DrawCard();
                if (replacement == null)
                {
                    break;
                }

                Hand.Add(replacement);
                drawnCount++;
                Console.WriteLine($"[MULLIGAN] {Name} pesca '{replacement.Name}' in sostituzione.");
            }

            // Rimette nel mazzo le carte sostituite e rimescola
            foreach (var returnedCard in validReplacements)
            {
                PlayerDeck.AddCard(returnedCard);
            }
            PlayerDeck.Shuffle();

            // Se il mazzo aveva meno carte di quelle sostituite, completa la pesca dopo il rimescolamento
            for (int i = drawnCount; i < cardsToDraw; i++)
            {
                Card? fallbackCard = PlayerDeck.DrawCard();
                if (fallbackCard == null)
                {
                    break;
                }

                Hand.Add(fallbackCard);
                Console.WriteLine($"[MULLIGAN] {Name} pesca '{fallbackCard.Name}' dopo il rimescolamento.");
            }

            return true;
        }

        private void SendToGraveyard(Card card)
        {
            if (card != null && !Graveyard.Contains(card))
            {
                Graveyard.Add(card);
            }
        }

        private void DrawAndAddCard()
        {
            Card? drawnCard = PlayerDeck.DrawCard();
            if (drawnCard != null)
            {
                if (Hand.Count >= MaxHandSize)
                {
                    Console.WriteLine($"-> [MANO PIENA] {Name} ha già {MaxHandSize} carte in mano: '{drawnCard.Name}' viene bruciata!");
                    return;
                }

                Hand.Add(drawnCard);
                Console.WriteLine($"-> {Name} pesca: {drawnCard.Name}");
            }
            else
            {
                Console.WriteLine($"-> Il mazzo è vuoto! {Name} subisce 2 danni da stanchezza (Fatigue).");
                Hp -= 2;
            }
        }

        public void StartTurn()
        {
            if (MaxMana < 10)
            {
                MaxMana++;
            }
            CurrentMana = MaxMana;

            // All'inizio del turno, tutte le creature sulla plancia possono attaccare
            foreach (var card in Board)
            {
                card.CanAttack = true;
            }

            Console.WriteLine($"\n--- Turno di {Name} ---");
            Console.WriteLine($"Mana: {CurrentMana}/{MaxMana} | HP: {Hp}");

            DrawAndAddCard();
        }

        public void EndTurn()
        {
            foreach (var card in Board)
            {
                card.CanAttack = false;
            }

            Console.WriteLine($"--- Fine turno di {Name} ---");
        }

        // Evocazione: sposta la carta dalla Mano alla Plancia rispettando il limite di plancia
        public bool PlayCard(Card card)
        {
            if (card is null)
            {
                Console.WriteLine("[ERRORE] Carta non valida.");
                return false;
            }

            if (card.CardType == "Creature" && Board.Count >= MaxBoardSize)
            {
                Console.WriteLine($"[ERRORE] Plancia piena ({MaxBoardSize}/{MaxBoardSize}): impossibile evocare '{card.Name}'.");
                return false;
            }

            if (CurrentMana >= card.Cost)
            {
                CurrentMana -= card.Cost;
                Hand.Remove(card);

                if (card.CardType == "Creature")
                {
                    card.CanAttack = card.HasCharge;
                    Board.Add(card);
                    Console.WriteLine($"[EVOCAZIONE] {Name} evoca '{card.Name}' sulla plancia! ({Board.Count}/{MaxBoardSize})");
                }
                else
                {
                    Console.WriteLine($"[MAGIA] {Name} gioca la magia '{card.Name}'!");
                }

                return true;
            }

            Console.WriteLine($"[ERRORE] Mana insufficiente per {card.Name}!");
            return false;
        }

        // Lancio Magia competitiva con bersaglio opzionale
        public bool CastSpell(Card spell, Player opponent, Card? targetCreature = null)
        {
            if (spell is null || spell.CardType != "Spell")
            {
                Console.WriteLine("[ERRORE] La carta selezionata non è una Magia.");
                return false;
            }

            if (opponent is null)
            {
                Console.WriteLine("[ERRORE] Avversario non valido.");
                return false;
            }

            if (CurrentMana < spell.Cost)
            {
                Console.WriteLine($"[ERRORE] Mana insufficiente per {spell.Name} (richiesto: {spell.Cost}, disponibile: {CurrentMana}).");
                return false;
            }

            switch (spell.SpellEffect)
            {
                case SpellEffectType.DamageTargetCreature:
                    if (targetCreature is null || !opponent.Board.Contains(targetCreature))
                    {
                        Console.WriteLine($"[ERRORE] Bersaglio creatura non valido per {spell.Name}.");
                        return false;
                    }

                    CurrentMana -= spell.Cost;
                    Hand.Remove(spell);
                    SendToGraveyard(spell);
                    targetCreature.CurrentDefense -= spell.EffectValue;
                    Console.WriteLine($"[MAGIA] {Name} lancia '{spell.Name}' su {targetCreature.Name} infliggendo {spell.EffectValue} danni!");

                    if (targetCreature.CurrentDefense <= 0)
                    {
                        Console.WriteLine($"[DISTRUZIONE] {targetCreature.Name} di {opponent.Name} è stata distrutta dalla magia!");
                        opponent.Board.Remove(targetCreature);
                        opponent.SendToGraveyard(targetCreature);
                    }
                    return true;

                case SpellEffectType.DamageOpponent:
                    CurrentMana -= spell.Cost;
                    Hand.Remove(spell);
                    SendToGraveyard(spell);
                    opponent.Hp -= spell.EffectValue;
                    Console.WriteLine($"[MAGIA] {Name} lancia '{spell.Name}' infliggendo {spell.EffectValue} danni diretti a {opponent.Name}! (HP {opponent.Name}: {opponent.Hp})");
                    return true;

                case SpellEffectType.HealPlayer:
                    CurrentMana -= spell.Cost;
                    Hand.Remove(spell);
                    SendToGraveyard(spell);
                    int hpPrima = Hp;
                    Hp = Math.Min(MaxHp, Hp + spell.EffectValue);
                    Console.WriteLine($"[MAGIA] {Name} lancia '{spell.Name}' e recupera {Hp - hpPrima} HP! (HP {Name}: {Hp}/{MaxHp})");
                    return true;

                case SpellEffectType.DrawCards:
                    CurrentMana -= spell.Cost;
                    Hand.Remove(spell);
                    SendToGraveyard(spell);
                    Console.WriteLine($"[MAGIA] {Name} lancia '{spell.Name}' e pesca {spell.EffectValue} carte!");
                    for (int i = 0; i < spell.EffectValue; i++)
                    {
                        DrawAndAddCard();
                    }
                    return true;

                default:
                    Console.WriteLine($"[ERRORE] Effetto magia non valido per {spell.Name}.");
                    return false;
            }
        }

        // Combattimento: Creatura vs Creatura (con controllo Provocazione)
        public void AttackCreature(Card attacker, Card target, Player opponent)
        {
            if (attacker is null || target is null || opponent is null)
            {
                Console.WriteLine("[ERRORE] Attaccante, bersaglio o avversario non validi.");
                return;
            }

            if (attacker.CardType != "Creature" || target.CardType != "Creature")
            {
                Console.WriteLine("[ERRORE] Il combattimento tra carte è consentito solo tra creature.");
                return;
            }

            if (!Board.Contains(attacker))
            {
                Console.WriteLine($"[ERRORE] {attacker.Name} non è presente sulla plancia di {Name}.");
                return;
            }

            if (!opponent.Board.Contains(target))
            {
                Console.WriteLine($"[ERRORE] {target.Name} non è presente sulla plancia di {opponent.Name}.");
                return;
            }

            if (!attacker.CanAttack)
            {
                Console.WriteLine($"[ERRORE] {attacker.Name} non può attaccare in questo turno!");
                return;
            }

            // REGOLA PROVOCAZIONE (Taunt): se l'avversario ha difensori con Provocazione, bisogna attaccare loro
            bool opponentHasTaunt = opponent.Board.Any(c => c.HasTaunt);
            if (opponentHasTaunt && !target.HasTaunt)
            {
                Console.WriteLine($"[ERRORE] Devi prima attaccare una creatura con Provocazione di {opponent.Name}!");
                return;
            }

            Console.WriteLine($"\n[ATTACCO] {attacker.Name} (ATK {attacker.Attack}/DEF {attacker.CurrentDefense}) attacca {target.Name} (ATK {target.Attack}/DEF {target.CurrentDefense}) di {opponent.Name}!");

            // Danno reciproco simultaneo
            target.CurrentDefense -= attacker.Attack;
            attacker.CurrentDefense -= target.Attack;
            attacker.CanAttack = false;

            // Controllo distruzione creatura bersaglio
            if (target.CurrentDefense <= 0)
            {
                Console.WriteLine($"[DISTRUZIONE] {target.Name} di {opponent.Name} è stata distrutta!");
                opponent.Board.Remove(target);
                opponent.SendToGraveyard(target);
            }

            // Controllo distruzione creatura attaccante
            if (attacker.CurrentDefense <= 0)
            {
                Console.WriteLine($"[DISTRUZIONE] {attacker.Name} di {Name} è stata distrutta nel contrattacco!");
                Board.Remove(attacker);
                SendToGraveyard(attacker);
            }
        }

        // Combattimento: Attacco diretto al giocatore avversario
        public void AttackDirectly(Card attacker, Player opponent)
        {
            if (!attacker.CanAttack)
            {
                Console.WriteLine($"[ERRORE] {attacker.Name} non può attaccare in questo turno!");
                return;
            }

            // REGOLA: Impossibile attaccare direttamente se l'avversario ha creature in difesa sulla plancia
            if (opponent.Board.Count > 0)
            {
                Console.WriteLine($"[ERRORE] Impossibile attaccare direttamente {opponent.Name}: ci sono {opponent.Board.Count} creature sulla sua plancia a fare da scudo!");
                return;
            }

            Console.WriteLine($"\n[ATTACCO DIRETTO] {attacker.Name} attacca direttamente {opponent.Name} per {attacker.Attack} danni!");
            opponent.Hp -= attacker.Attack;
            attacker.CanAttack = false;

            Console.WriteLine($"-> Punti vita di {opponent.Name}: {opponent.Hp} HP");
        }
    }
}