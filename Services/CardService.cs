using DalSoft.RestClient;
using PokemonBot_sample.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace PokemonBot_sample.Services
{
    public class CardService
    {
        private readonly dynamic _client;

        public CardService()
        {
            _client = new RestClient("https://db.ygoprodeck.com/api/v7");
        }

        public async Task<Card> GetCardInfo(string cardName)
        {
            try
            {
                dynamic result = await _client.cardinfo.get(new { name = cardName });
                if (result == null || result.data == null) return null;

                var cardData = result.data[0];
                return ParseCardData(cardData);
            }
            catch { return null; }
        }

        public async Task<Card> GetRandomCard()
        {
            try
            {
                dynamic result = await _client.randomcard.get();
                if (result == null) return null;

                return ParseCardData(result);
            }
            catch { return null; }
        }

        private Card ParseCardData(dynamic cardData)
        {
            var card = new Card
            {
                Id = cardData.id,
                Name = cardData.name,
                Type = cardData.type,
                Description = cardData.desc,
                Atk = cardData.atk ?? 0,
                Def = cardData.def ?? 0,
                Level = cardData.level ?? 0,
                Race = cardData.race,
                Attribute = cardData.attribute,
                ImageUrl = cardData.card_images[0].image_url
            };

            // Assign tier based on custom logic
            card.Tier = GetTier(card);

            return card;
        }

        private string GetTier(Card card)
        {
            string name = card.Name.ToLower();
            if (name.Contains("dark magician") || name.Contains("blue-eyes white dragon") || name.Contains("exodia"))
            {
                return "S";
            }
            if (card.Atk >= 3000) return "6";
            if (card.Atk >= 2500) return "5";
            if (card.Atk >= 2000) return "4";
            if (card.Atk >= 1500) return "3";
            if (card.Atk >= 1000) return "2";
            return "1";
        }

        public async Task<Card> GetRandomCardByTier(string tier)
        {
            for (int i = 0; i < 50; i++) // Limit to 50 attempts
            {
                var card = await GetRandomCard();
                if (card != null && card.Tier.Equals(tier, System.StringComparison.InvariantCultureIgnoreCase))
                {
                    return card;
                }
            }
            return null; // Could not find a card of that tier
        }
    }
}
