using System;

namespace HeroEngine.Core.Models
{
    public class Warrior : AHeroes
    {
        private const int HP_PER_LEVEL = 25;
        private const int ARMOR_PER_LEVEL = 10;
        private const int DMG_PER_LEVEL = 5;

        private const int BASE_HP = 100;
        private const int BASE_ARMOR = 25;
        private const int BASE_DAMAGE = 20;

        private const string BATTLE_CRY = "'FOR THE ABSOLUTE!'";

        private int Armor;

        public Warrior(string name, int level) : base(name, level) 
        {
            // Stats base for level 1
            int baseHP = BASE_HP;
            int baseArmor = BASE_ARMOR;
            int baseDamage = BASE_DAMAGE;

            // Scalable
            MaxHP = baseHP + (level * HP_PER_LEVEL);
            Armor = baseArmor + (level * ARMOR_PER_LEVEL);
            DmgAttack = baseDamage + (level * DMG_PER_LEVEL);

            CurrentHP = MaxHP;
        }

        public override void Presentation()
        {
            Console.WriteLine($"==={Name}'s STATS===");
            Console.WriteLine($"Level: {Level}, HP: {MaxHP}, Armor: {Armor}, Damage: {DmgAttack}");
            Console.WriteLine($"Battle Cry: {BATTLE_CRY}");
        }
        
        public override void Attack()
        {
            Console.WriteLine($"Battle Cry: {BATTLE_CRY}");
            Console.WriteLine($"{Name} attacks! Deals {DmgAttack} damage.");
        }

        public override void ReceiveDamage(int dmgReceived)
        {
            int netDmg = Math.Max(0, dmgReceived - Armor); //The use of Math to avoid negative dmg
            CurrentHP -= netDmg;

            if (CurrentHP < 0)
                CurrentHP = 0;

            Console.WriteLine($"{Name} receives {dmgReceived} damage -> absorbed {Armor} by armor -> net damage: {netDmg}");
            Console.WriteLine($"HP: {CurrentHP}/{MaxHP}");

        }
    }
}
