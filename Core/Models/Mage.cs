using System;

namespace HeroEngine.Core.Models
{
    public class Mage : AHeroes
    {
        private const int HP_PER_LEVEL = 15;
        private const int MANA_PER_LEVEL = 15;
        private const int DMG_PER_LEVEL = 20;

        private const int BASE_HP = 100;
        private const int BASE_MANA = 25;
        private const int BASE_DAMAGE = 30;

        private int Mana { get; set; }
        private static int WeaponLevel { get; set; } = 5;

        public Mage(string name, int level) : base(name, level)
        {
            // Stats base for level 1
            int baseHP = BASE_HP;
            int baseMana = BASE_MANA;
            int baseDamage = BASE_DAMAGE;

            // Scalable
            MaxHP = baseHP + (level * HP_PER_LEVEL);
            Mana = baseMana + (level * MANA_PER_LEVEL);
            DmgAttack = baseDamage + (level * DMG_PER_LEVEL);

            CurrentHP = MaxHP;
        }

        public override void Presentation()
        {
            Console.WriteLine($"==={Name}'s STATS===");
            Console.WriteLine($"Level: {Level}, HP: {MaxHP}, Mana: {Mana}, Damage: {DmgAttack}, Weapon Level: {WeaponLevel}");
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
