using System;
using System.Collections.Generic;

namespace PokemonBot_sample.Services
{
    public class TypeChartService
    {
        private readonly Dictionary<string, Dictionary<string, double>> _typeChart;

        public TypeChartService()
        {
            _typeChart = new Dictionary<string, Dictionary<string, double>>(StringComparer.InvariantCultureIgnoreCase)
            {
                { "normal", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "rock", 0.5 }, { "ghost", 0 }, { "steel", 0.5 } } },
                { "fire", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "fire", 0.5 }, { "water", 0.5 }, { "grass", 2 }, { "ice", 2 }, { "bug", 2 }, { "rock", 0.5 }, { "dragon", 0.5 }, { "steel", 2 } } },
                { "water", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "fire", 2 }, { "water", 0.5 }, { "grass", 0.5 }, { "ground", 2 }, { "rock", 2 }, { "dragon", 0.5 } } },
                { "electric", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "water", 2 }, { "electric", 0.5 }, { "grass", 0.5 }, { "ground", 0 }, { "flying", 2 }, { "dragon", 0.5 } } },
                { "grass", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "fire", 0.5 }, { "water", 2 }, { "grass", 0.5 }, { "poison", 0.5 }, { "ground", 2 }, { "flying", 0.5 }, { "bug", 0.5 }, { "rock", 2 }, { "dragon", 0.5 }, { "steel", 0.5 } } },
                { "ice", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "fire", 0.5 }, { "water", 0.5 }, { "grass", 2 }, { "ice", 0.5 }, { "ground", 2 }, { "flying", 2 }, { "dragon", 2 }, { "steel", 0.5 } } },
                { "fighting", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "normal", 2 }, { "ice", 2 }, { "poison", 0.5 }, { "flying", 0.5 }, { "psychic", 0.5 }, { "bug", 0.5 }, { "rock", 2 }, { "ghost", 0 }, { "dark", 2 }, { "steel", 2 }, { "fairy", 0.5 } } },
                { "poison", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "grass", 2 }, { "poison", 0.5 }, { "ground", 0.5 }, { "rock", 0.5 }, { "ghost", 0.5 }, { "steel", 0 }, { "fairy", 2 } } },
                { "ground", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "fire", 2 }, { "electric", 2 }, { "grass", 0.5 }, { "poison", 2 }, { "flying", 0 }, { "bug", 0.5 }, { "rock", 2 }, { "steel", 2 } } },
                { "flying", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "electric", 0.5 }, { "grass", 2 }, { "fighting", 2 }, { "bug", 2 }, { "rock", 0.5 }, { "steel", 0.5 } } },
                { "psychic", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "fighting", 2 }, { "poison", 2 }, { "psychic", 0.5 }, { "dark", 0 }, { "steel", 0.5 } } },
                { "bug", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "fire", 0.5 }, { "grass", 2 }, { "fighting", 0.5 }, { "poison", 0.5 }, { "flying", 0.5 }, { "psychic", 2 }, { "ghost", 0.5 }, { "dark", 2 }, { "steel", 0.5 }, { "fairy", 0.5 } } },
                { "rock", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "fire", 2 }, { "ice", 2 }, { "fighting", 0.5 }, { "ground", 0.5 }, { "flying", 2 }, { "bug", 2 }, { "steel", 0.5 } } },
                { "ghost", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "normal", 0 }, { "psychic", 2 }, { "ghost", 2 }, { "dark", 0.5 } } },
                { "dragon", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "dragon", 2 }, { "steel", 0.5 }, { "fairy", 0 } } },
                { "dark", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "fighting", 0.5 }, { "psychic", 2 }, { "ghost", 2 }, { "dark", 0.5 }, { "fairy", 0.5 } } },
                { "steel", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "fire", 0.5 }, { "water", 0.5 }, { "electric", 0.5 }, { "ice", 2 }, { "rock", 2 }, { "steel", 0.5 }, { "fairy", 2 } } },
                { "fairy", new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { { "fire", 0.5 }, { "fighting", 2 }, { "poison", 0.5 }, { "dragon", 2 }, { "dark", 2 }, { "steel", 0.5 } } }
            };
        }

        public double GetEffectiveness(string attackType, string defenseType)
        {
            if (_typeChart.TryGetValue(attackType, out var effectiveness) && effectiveness.TryGetValue(defenseType, out var multiplier))
            {
                return multiplier;
            }
            return 1.0; // Default effectiveness
        }
    }
}
