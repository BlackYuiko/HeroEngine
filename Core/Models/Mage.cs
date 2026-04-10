using HeroEngine.UI;
using System;

namespace HeroEngine.Core.Models
{
    public class Mage : AHeroes
    {
        private int Mana { get; set; }
        private static int WeaponLevel { get; set; } = 5;

        public Mage(string name, int level) : base(name, level)
        {
            // Stats base for level 1
            int baseHP = UIConfig.MageBaseHP;
            int baseMana = UIConfig.MageBaseMana;
            int baseDamage = UIConfig.MageBaseDmg;

            // Scalable
            MaxHP = baseHP + (level * UIConfig.MageHPPerLevel);
            Mana = baseMana + (level * UIConfig.MageManaPerLevel);
            DmgAttack = baseDamage + (level * UIConfig.MageDmgPerLevel);

            CurrentHP = MaxHP;
        }

        public override void Presentation()
        {
            Console.WriteLine($"==={Name}'s STATS===");
            Console.WriteLine($"Level: {Level}, HP: {CurrentHP}, Mana: {Mana}, Damage: {DmgAttack}, Weapon Level: {WeaponLevel}");
        }

        public override void Attack()
        {
            Console.WriteLine($"{Name} attacks! Deals {DmgAttack} damage.");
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
