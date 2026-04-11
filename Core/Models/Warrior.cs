using HeroEngine.UI;
using System;

namespace HeroEngine.Core.Models
{
    public class Warrior : AHeroes
    {

        private readonly string battleCry = UIConfig.BattleCry;

        private int Armor;

        public Warrior(string name, int level) : base(name, level) 
        {
            // Stats base for level 1
            int baseHP = UIConfig.WarriorBaseHP;
            int baseArmor = UIConfig.WarriorBaseArmor;
            int baseDamage = UIConfig.WarriorBaseDmg;

            // Scalable
            MaxHP = baseHP + (level * UIConfig.WarriorHPPerLevel);
            Armor = baseArmor + (level * UIConfig.WarriorArmorPerLevel);
            DmgAttack = baseDamage + (level * UIConfig.WarriorDmgPerLevel);

            CurrentHP = MaxHP;
        }

        public override void Presentation()
        {
            Console.WriteLine($"==={Name}'s STATS===");
            Console.WriteLine($"Level: {Level}, HP: {CurrentHP}, Armor: {Armor}, Damage: {DmgAttack}");
            Console.WriteLine($"Battle Cry: {battleCry}");
        }
        
        public override void Attack()
        {
            Console.WriteLine($"Battle Cry: {battleCry}");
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
