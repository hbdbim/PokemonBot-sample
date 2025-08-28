using PokemonBot_sample.Models;
using System.Collections.Generic;
using System.Linq;

namespace PokemonBot_sample.Services
{
    public class ItemService
    {
        private readonly List<Item> _items;

        public ItemService()
        {
            _items = new List<Item>
            {
                new Item { Id = 1, Name = "Poké Ball", Description = "A device for catching wild Pokémon.", Price = 200 },
                new Item { Id = 2, Name = "Great Ball", Description = "A good, high-performance Ball.", Price = 600 },
                new Item { Id = 3, Name = "Ultra Ball", Description = "An ultra-performance Ball.", Price = 1200 },
                new Item { Id = 4, Name = "Master Ball", Description = "The best Ball with the ultimate performance.", Price = 1000000 },
                new Item { Id = 5, Name = "Potion", Description = "Restores the HP of a Pokémon by 20 points.", Price = 300 },
                new Item { Id = 6, Name = "Super Potion", Description = "Restores the HP of a Pokémon by 50 points.", Price = 700 },
                new Item { Id = 7, Name = "Hyper Potion", Description = "Restores the HP of a Pokémon by 200 points.", Price = 1200 },
                new Item { Id = 8, Name = "Key Stone", Description = "A stone that allows Mega Evolution.", Price = 50000 },
                // Mega Stones would be added here
            };
        }

        public List<Item> GetItems()
        {
            return _items;
        }

        public Item GetItem(int id)
        {
            return _items.FirstOrDefault(i => i.Id == id);
        }
    }
}
