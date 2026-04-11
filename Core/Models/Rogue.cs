using HeroEngine.UI;
using System;

namespace HeroEngine.Core.Models
{
    public class Rogue : AHeroes
    {
        private double DmgMultiplier { get; set; }
        private static int HiddenWeapons { get; set; } = 3;

        public Rogue(string name, int level) : base(name, level)
        {
            // Stats base for level 1
            int baseHP = UIConfig.RogueBaseHP;
            int baseDamage = UIConfig.RogueBaseDmg;
            double baseCritDamage = UIConfig.RogueBaseDmgMultiplier;

            // Scalable
            MaxHP = baseHP + (level * UIConfig.RogueHPPerLevel);
            DmgAttack = baseDamage + (level * UIConfig.RogueDmgPerLevel);
            DmgMultiplier = baseCritDamage + (level * UIConfig.RogueDmgMultiplierPerLevel);

            CurrentHP = MaxHP;
        }

        public override void Presentation()
        {
            Console.WriteLine($"==={Name}'s STATS===");
            Console.WriteLine($"Level: {Level}, HP: {CurrentHP}, Damage: {DmgAttack} DmgMultiplier: {Math.Round(DmgMultiplier, 2)}, Hidden Weapons: {HiddenWeapons}");
        }

        public override void Attack()
        {
            double totalDmg = DmgAttack * DmgMultiplier; 
            Console.WriteLine($"{Name} attacks! Deals {Math.Round(totalDmg,2)} damage.");
        }

        public override void ReceiveDamage(int dmgReceived)
        {
            CurrentHP -= dmgReceived;
            if (CurrentHP < 0)
                CurrentHP = 0;

            Console.WriteLine($"{Name} receives {dmgReceived} damage!");

            Console.WriteLine($"HP: {CurrentHP}/{MaxHP}");
        }
    }
}
