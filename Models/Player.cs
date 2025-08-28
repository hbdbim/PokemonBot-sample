namespace PokemonBot_sample.Models
{
    public class Player
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public UserRole Role { get; set; }
        public bool IsBanned { get; set; } = false;
        public string Rank { get; set; }
        public int PlayerLevel { get; set; } = 1;
        public long PlayerExperience { get; set; } = 0;
        public long Money { get; set; }
        public List<Pokemon> Party { get; set; }
        public List<Pokemon> Pc { get; set; }
        public List<Item> Bag { get; set; }
        public List<Card> Deck { get; set; } = new List<Card>();
        public List<Card> Collection { get; set; } = new List<Card>();

        // For move learning
        public bool IsLearningMove { get; set; } = false;
        public string PendingMoveToLearn { get; set; }
        public string PokemonLearningMoveName { get; set; }
    }
}
