using System;

namespace PokemonBot_sample.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class CooldownAttribute : Attribute
    {
        public int CooldownSeconds { get; }

        public CooldownAttribute(int seconds)
        {
            CooldownSeconds = seconds;
        }
    }
}
