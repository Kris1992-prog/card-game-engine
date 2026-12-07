using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace CardGameEngine
{
    public static class CardCatalogLoader
    {
        private sealed class CardJsonDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public int Cost { get; set; }
            public int ManaCost { get; set; }
            public int Attack { get; set; }
            public int MaxDefense { get; set; }
            public int Health { get; set; }
            public string? CardType { get; set; }
            public bool HasTaunt { get; set; }
            public bool HasCharge { get; set; }
            public SpellEffectType SpellEffect { get; set; }
            public int EffectValue { get; set; }
        }

        public static List<Card> LoadFromFile(string relativePath = "cards.json")
        {
            string fullPath = Path.Combine(AppContext.BaseDirectory, relativePath);

            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"File delle carte non trovato in: {fullPath}", fullPath);
            }

            string jsonContent = File.ReadAllText(fullPath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var rawCards = JsonSerializer.Deserialize<List<CardJsonDto>>(jsonContent, options);

            if (rawCards is null || rawCards.Count == 0)
            {
                throw new InvalidOperationException("Il file JSON non contiene carte valide.");
            }

            var cards = new List<Card>(rawCards.Count);
            foreach (var raw in rawCards)
            {
                int cost = raw.Cost > 0 ? raw.Cost : raw.ManaCost;
                int defense = raw.MaxDefense > 0 ? raw.MaxDefense : raw.Health;
                string cardType = string.IsNullOrWhiteSpace(raw.CardType) ? "Creature" : raw.CardType;

                cards.Add(new Card(
                    raw.Id,
                    raw.Name,
                    cost,
                    raw.Attack,
                    defense,
                    cardType,
                    raw.HasTaunt,
                    raw.HasCharge,
                    raw.SpellEffect,
                    raw.EffectValue));
            }

            return cards;
        }
    }
}