using System;

namespace HeroEngine.Core.Models
{
    public class Rogue : AHeroes
    {
        private const int HP_PER_LEVEL = 20;
        private const int DMG_PER_LEVEL = 10;
        private const double DMG_MULTIPLIER_PER_LEVEL = 0.1;

        private const int BASE_HP = 100;
        private const int BASE_DAMAGE = 25;
        private const double BASE_DMG_MULTIPLIER = 1.3;

        private double DmgMultiplier { get; set; }
        private static int HiddenWeapons { get; set; } = 3;

        public Rogue(string name, int level) : base(name, level)
        {
            // Stats base for level 1
            int baseHP = BASE_HP;
            int baseDamage = BASE_DAMAGE;
            double baseCritDamage = BASE_DMG_MULTIPLIER;

            // Scalable
            MaxHP = baseHP + (level * HP_PER_LEVEL);
            DmgAttack = baseDamage + (level * DMG_PER_LEVEL);
            DmgMultiplier = baseCritDamage + (level * DMG_MULTIPLIER_PER_LEVEL);

            CurrentHP = MaxHP;
        }

        public override void Presentation()
        {
            Console.WriteLine($"==={Name}'s STATS===");
            Console.WriteLine($"Level: {Level}, HP: {MaxHP}, Damage: {DmgAttack} DmgMultiplier: {Math.Round(DmgMultiplier, 2)}, Hidden Weapons: {HiddenWeapons}");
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
