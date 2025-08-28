namespace PokemonBot_sample.Models
{
    public class Card
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public int Atk { get; set; }
        public int Def { get; set; }
        public int Level { get; set; }
        public string Race { get; set; }
        public string Attribute { get; set; }
        public string ImageUrl { get; set; }
        public string Tier { get; set; } // Custom property
    }
}
