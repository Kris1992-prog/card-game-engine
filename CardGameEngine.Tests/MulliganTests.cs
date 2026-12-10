using System.Collections.Generic;
using System.Linq;
using Xunit;
using CardGameEngine;

namespace CardGameEngine.Tests
{
    public class MulliganTests
    {
        private static List<Card> CreateSampleDeck(int count = 6)
        {
            var deck = new List<Card>(count);
            for (int i = 1; i <= count; i++)
            {
                deck.Add(new Card(i, $"Carta {i}", i, i, i + 1, "Creature"));
            }
            return deck;
        }

        [Fact]
        public void DrawStartingHand_DrawsRequestedCardsFromDeck()
        {
            var player = new Player("Bot 1", 20, CreateSampleDeck(6));

            player.DrawStartingHand(3);

            Assert.Equal(3, player.Hand.Count);
            Assert.Equal(3, player.PlayerDeck.RemainingCards);
            Assert.False(player.HasMulliganed);
        }

        [Fact]
        public void Mulligan_ReplacesSelectedCardsAndReturnsOldOnesToDeck()
        {
            var player = new Player("Bot 1", 20, CreateSampleDeck(6));
            player.DrawStartingHand(3);

            Card cardToKeep = player.Hand[0];
            List<Card> cardsToReplace = new List<Card> { player.Hand[1], player.Hand[2] };

            bool result = player.Mulligan(cardsToReplace);

            Assert.True(result);
            Assert.True(player.HasMulliganed);
            Assert.Equal(3, player.Hand.Count);
            Assert.Equal(3, player.PlayerDeck.RemainingCards);
            Assert.Contains(cardToKeep, player.Hand);
            Assert.DoesNotContain(cardsToReplace[0], player.Hand);
            Assert.DoesNotContain(cardsToReplace[1], player.Hand);
        }

        [Fact]
        public void Mulligan_CalledTwice_ReturnsFalseOnSecondAttempt()
        {
            var player = new Player("Bot 1", 20, CreateSampleDeck(6));
            player.DrawStartingHand(3);

            bool firstAttempt = player.Mulligan(new[] { player.Hand[0] });
            List<Card> handAfterFirstMulligan = player.Hand.ToList();

            bool secondAttempt = player.Mulligan(new[] { player.Hand[1] });

            Assert.True(firstAttempt);
            Assert.False(secondAttempt);
            Assert.Equal(handAfterFirstMulligan, player.Hand);
        }

        [Fact]
        public void Mulligan_WithNullSelection_KeepsCurrentHandAndMarksCompleted()
        {
            var player = new Player("Bot 1", 20, CreateSampleDeck(6));
            player.DrawStartingHand(3);
            List<Card> initialHand = player.Hand.ToList();

            bool result = player.Mulligan(null);

            Assert.True(result);
            Assert.True(player.HasMulliganed);
            Assert.Equal(initialHand, player.Hand);
            Assert.Equal(3, player.PlayerDeck.RemainingCards);
        }
    }
}