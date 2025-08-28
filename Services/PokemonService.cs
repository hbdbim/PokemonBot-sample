using DalSoft.RestClient;
using PokemonBot_sample.Models;
using System.Linq;
using System.Threading.Tasks;

namespace PokemonBot_sample.Services
{
    public class PokemonService
    {
        private readonly dynamic _client;

        public PokemonService()
        {
            _client = new RestClient("https://pokeapi.co/api/v2");
        }

        public async Task<Pokemon> GetPokemonInfo(string pokemonIdentifier)
        {
            try
            {
                dynamic result = await _client.pokemon.Get(pokemonIdentifier.ToLower());
                if (result == null) return null;

                dynamic speciesResult = await _client.pokemon_species.Get(pokemonIdentifier.ToLower());

                var pokemon = new Pokemon
                {
                    Id = result.id,
                    Name = result.name,
                    BaseExperience = result.base_experience,
                    Hp = result.stats[0].base_stat,
                    CurrentHp = result.stats[0].base_stat, // Start with full HP
                    Attack = result.stats[1].base_stat,
                    Defense = result.stats[2].base_stat,
                    SpecialAttack = result.stats[3].base_stat,
                    SpecialDefense = result.stats[4].base_stat,
                    Speed = result.stats[5].base_stat,
                    CatchRate = speciesResult.capture_rate,
                    ImageUrl = $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/{result.id}.png"
                };

                foreach (var typeInfo in result.types)
                {
                    pokemon.Types.Add((string)typeInfo.type.name);
                }

                // Get all level-up moves
                foreach (var moveInfo in result.moves)
                {
                    foreach (var versionGroup in moveInfo.version_group_details)
                    {
                        if ((string)versionGroup.move_learn_method.name == "level-up")
                        {
                            var levelLearned = (int)versionGroup.level_learned_at;
                            if (levelLearned > 0)
                            {
                                pokemon.LevelUpMoves.Add(new LevelUpMove { Name = moveInfo.move.name, Level = levelLearned });
                            }
                        }
                    }
                }
                pokemon.LevelUpMoves = pokemon.LevelUpMoves.DistinctBy(m => m.Name).OrderBy(m => m.Level).ToList();

                // Assign moves based on current level (for newly created pokemon)
                foreach (var move in pokemon.LevelUpMoves.Where(m => m.Level <= 5).Take(4))
                {
                    dynamic moveResult = await _client.move.Get(move.Name);
                    if (moveResult != null)
                    {
                        pokemon.Moves.Add(new Move
                        {
                            Name = moveResult.name,
                            Power = moveResult.power ?? 0,
                            Accuracy = moveResult.accuracy ?? 100,
                            Pp = moveResult.pp ?? 10,
                            Type = moveResult.type.name
                        });
                    }
                }

                return pokemon;
            }
            catch
            {
                return null;
            }
        }

        public async Task<Move> GetMoveInfo(string moveName)
        {
            try
            {
                dynamic moveResult = await _client.move.Get(moveName);
                if (moveResult == null) return null;

                return new Move
                {
                    Name = moveResult.name,
                    Power = moveResult.power ?? 0,
                    Accuracy = moveResult.accuracy ?? 100,
                    Pp = moveResult.pp ?? 10,
                    Type = moveResult.type.name
                };
            }
            catch
            {
                return null;
            }
        }
    }
}
