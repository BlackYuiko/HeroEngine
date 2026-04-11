using HeroEngine.Interfaces;
using HeroEngine.UI;
using System;

namespace HeroEngine.Core.Models
{
    public class Mage : AHeroes, IAbilityUser
    {
        private int Mana { get; set; }

        private int CurrentMana { get; set; }
        private static int WeaponLevel { get; set; } = 5;

        private List<IAbility> abilities = new();

        public IReadOnlyList<IAbility> Abilities => abilities;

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
            CurrentMana = Mana;
        }
        public void AddAbility(IAbility ability)
        {
            bool alreadyHasAbility = abilities.Any(a => a.Name == ability.Name);

            if (alreadyHasAbility)
            {
                Console.WriteLine($"{Name} already has the ability {ability.Name}.");
                return;
            }

            abilities.Add(ability);
            Console.WriteLine($"\n{ability.Name} assigned to {Name}.");
        }

        public void UseAbility(IAbility ability)
        {
            if (CurrentMana < ability.ManaCost)
            {
                Console.WriteLine(UIConfig.MsgNoMana);
                return;
            }

            CurrentMana -= ability.ManaCost;
            if (CurrentMana < 0)
                CurrentMana = 0;

            Console.WriteLine($"Mana: {CurrentMana}/{Mana}");

            ability.Use(this);
        }

        public override void Presentation()
        {
            Console.WriteLine($"==={Name}'s STATS===");
            Console.WriteLine($"Level: {Level}, HP: {CurrentHP}, Mana: {CurrentMana}/{Mana}, Damage: {DmgAttack}, Weapon Level: {WeaponLevel}");
            Console.WriteLine(UIConfig.MsgAbilities);
            if (!abilities.Any())
            {
                Console.WriteLine(UIConfig.MsgAbilitiesNone);
            }
            else
            {
                foreach (var ability in abilities.OrderByDescending(a => a.Rarity).ToList())
                {
                    Console.WriteLine($" - {ability.Name} [{ability.Rarity}]");
                }
            }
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
