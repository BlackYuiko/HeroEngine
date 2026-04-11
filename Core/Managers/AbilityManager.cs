using HeroEngine.Interfaces;
using System;

namespace HeroEngine.Core.Managers
{
    public static class AbilityManager
    {
        public static List<IAbility> Abilities = new List<IAbility>();

        public static void AddAbility(IAbility ability)
        {
            Abilities.Add(ability);
        }

        public static List<IAbility> GetAbilities()
        {
            return Abilities;
        }
    }
}