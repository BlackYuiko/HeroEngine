using HeroEngine.Core.Enums;
using HeroEngine.Core.Models;
using System;

namespace HeroEngine.Interfaces
{
    public interface IAbility
    {
        public string Name { get; set; }
        public int ManaCost {get; set;}

        public AbilityType AbilityType { get; set; }

        public AbilityRarity AbilityRarity { get; set; }
    }
}
