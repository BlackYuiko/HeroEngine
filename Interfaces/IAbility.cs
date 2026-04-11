using HeroEngine.Core.Enums;
using HeroEngine.Core.Models;
using System;

namespace HeroEngine.Interfaces
{
    public interface IAbility
    {
        string Name { get; }
        int ManaCost {get; }
        AbilityType Type { get; }
        AbilityRarity Rarity { get; }

        void Use(AHeroes caster);
        void AbilityPresentation();
    }
}
