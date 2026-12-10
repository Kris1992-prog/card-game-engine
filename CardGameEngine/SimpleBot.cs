using System;
using System.Collections.Generic;
using System.Linq;

namespace CardGameEngine
{
    public class SimpleBot
    {
        public void PerformMulligan(Player player, int maxKeepCost = 3)
        {
            if (player is null || player.HasMulliganed)
            {
                return;
            }

            List<Card> expensiveCards = player.Hand
                .Where(c => c.Cost > maxKeepCost)
                .ToList();

            player.Mulligan(expensiveCards);
        }

        public void PlayTurn(GameManager game)
        {
            if (game is null || game.IsGameOver)
            {
                return;
            }

            Player me = game.CurrentPlayer;
            Player enemy = game.OpponentPlayer;

            // 1. Gioca le magie finché ci sono magie giocabili e la partita è attiva
            bool playedSpellInLoop;
            do
            {
                playedSpellInLoop = false;
                if (game.IsGameOver)
                {
                    return;
                }

                List<Card> playableSpells = me.Hand
                    .Where(c => c.CardType == "Spell" && c.Cost <= me.CurrentMana)
                    .ToList();

                foreach (var spell in playableSpells)
                {
                    if (game.IsGameOver || me.CurrentMana < spell.Cost || !me.Hand.Contains(spell))
                    {
                        continue;
                    }

                    if (TryCastSpellSmart(game, me, enemy, spell))
                    {
                        playedSpellInLoop = true;
                        break;
                    }
                }
            } while (playedSpellInLoop);

            // 2. Evoca creature finché c'è mana e spazio sulla plancia
            bool playedCreatureInLoop;
            do
            {
                playedCreatureInLoop = false;
                if (game.IsGameOver || me.Board.Count >= Player.MaxBoardSize)
                {
                    break;
                }

                Card? creatureToPlay = me.Hand
                    .Where(c => c.CardType == "Creature" && c.Cost <= me.CurrentMana)
                    .OrderByDescending(c => c.Attack)
                    .FirstOrDefault();

                if (creatureToPlay != null && game.PlayCard(creatureToPlay))
                {
                    playedCreatureInLoop = true;
                }
            } while (playedCreatureInLoop);

            // 3. Attacca con tutte le creature che possono attaccare
            List<Card> attackers = me.Board
                .Where(c => c.CardType == "Creature" && c.CanAttack)
                .ToList();

            foreach (var attacker in attackers)
            {
                if (game.IsGameOver)
                {
                    return;
                }

                if (!me.Board.Contains(attacker) || !attacker.CanAttack)
                {
                    continue;
                }

                if (enemy.Board.Count > 0)
                {
                    Card? target = ChooseTargetCreature(enemy.Board);
                    if (target != null)
                    {
                        game.AttackCreature(attacker, target);
                    }
                }
                else
                {
                    game.AttackDirectly(attacker);
                }
            }
        }

        private bool TryCastSpellSmart(GameManager game, Player me, Player enemy, Card spell)
        {
            switch (spell.SpellEffect)
            {
                case SpellEffectType.HealPlayer:
                    if (me.Hp < me.MaxHp)
                    {
                        return game.CastSpell(spell);
                    }
                    return false;

                case SpellEffectType.DamageOpponent:
                    return game.CastSpell(spell);

                case SpellEffectType.DamageTargetCreature:
                    Card? targetCreature = enemy.Board
                        .OrderByDescending(c => c.HasTaunt)
                        .ThenBy(c => c.CurrentDefense)
                        .FirstOrDefault();

                    if (targetCreature != null)
                    {
                        return game.CastSpell(spell, targetCreature);
                    }
                    return false;

                case SpellEffectType.DrawCards:
                    if (me.Hand.Count < Player.MaxHandSize)
                    {
                        return game.CastSpell(spell);
                    }
                    return false;

                default:
                    return false;
            }
        }

        private Card? ChooseTargetCreature(List<Card> enemyBoard)
        {
            List<Card> taunts = enemyBoard.Where(c => c.HasTaunt).ToList();
            List<Card> candidates = taunts.Count > 0 ? taunts : enemyBoard;

            // Preferisce eliminare una creatura che possiamo distruggere o con difesa più bassa
            return candidates
                .OrderBy(c => c.CurrentDefense)
                .FirstOrDefault();
        }
    }
}