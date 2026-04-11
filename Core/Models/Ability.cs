using HeroEngine.Core.Enums;
using HeroEngine.Interfaces;
using HeroEngine.UI;
using System;

namespace HeroEngine.Core.Models
{
    public class Ability : IAbility
    {
        public string Name { get; }
        public int ManaCost { get; }
        public AbilityType Type { get; }
        public AbilityRarity Rarity { get; }

        public Ability(string name, int manaCost, AbilityType type, AbilityRarity rarity)
        {
            Name = name;
            ManaCost = manaCost;
            Type = type;
            Rarity = rarity;
        }

        public void Use(AHeroes hero) 
        {
            Console.WriteLine($"{hero.Name} uses {Name}!");

            double multiplier = GetRarityMultiplier(Rarity);

            switch (Type)
            {
                case AbilityType.Attack:
                    
                    break;

                case AbilityType.Healing:
                    int heal = (int)(UIConfig.BaseHeal * multiplier);
                    hero.Heal(heal);
                    break;

                case AbilityType.Defense:
                    
                    break;

                case AbilityType.Support:
                    string msgSupport = UIConfig.MsgSupport;
                    hero.Support(msgSupport);
                    break;
            }
        }

        public static double GetRarityMultiplier(AbilityRarity rarity)
        {
            return rarity switch
            {
                AbilityRarity.Common => 1.0,
                AbilityRarity.Rare => 1.5,
                AbilityRarity.Epic => 2.0,
                AbilityRarity.Legendary => 3.0,
                _ => 1.0
            };
        }

        public void AbilityPresentation()
        {
            Console.WriteLine($"==={Name}===");
            Console.WriteLine($"Type: {Type}, Rarity: {Rarity}, ManaCost: {ManaCost}");
        }
    }
}
