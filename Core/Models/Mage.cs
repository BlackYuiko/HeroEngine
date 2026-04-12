using HeroEngine.Interfaces;
using HeroEngine.UI;
using System;

namespace HeroEngine.Core.Models
{
    /// <summary>
    /// Represents a Mage hero class focused on magical abilities and high damage output.
    /// Relies on abilities rather than basic attacks for effectiveness.
    /// </summary>
    public class Mage : AHeroes, IAbilityUser
    {
        private int Mana { get; set; }

        private int CurrentMana { get; set; }
        private static int WeaponLevel { get; set; } = 5;

        private List<IAbility> abilities = new();

        public IReadOnlyList<IAbility> Abilities => abilities;

        public Mage(string name, int level) : base(name, level)
        {
            int baseHP = UIConfig.Mage.MageBaseHP;
            int baseMana = UIConfig.Mage.MageBaseMana;
            int baseDamage = UIConfig.Mage.MageBaseDmg;

            MaxHP = baseHP + (level * UIConfig.Mage.MageHPPerLevel);
            Mana = baseMana + (level * UIConfig.Mage.MageManaPerLevel);
            DmgAttack = baseDamage + (level * UIConfig.Mage.MageDmgPerLevel);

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

        public void UseAbility(IAbility ability, ICombatant target)
        {
            if (CurrentMana < ability.ManaCost)
            {
                Console.WriteLine(UIConfig.General.MsgNoMana);
                return;
            }

            CurrentMana -= ability.ManaCost;
            if (CurrentMana < 0)
                CurrentMana = 0;

            ability.Use(this, target);
            Console.WriteLine($" Mana: {CurrentMana}/{Mana}");
        }

        public override void Presentation()
        {
            Console.WriteLine(UIConfig.General.NameStats, Name);
            Console.WriteLine($"Level: {Level}, HP: {CurrentHP}/{MaxHP}, Mana: {CurrentMana}/{Mana}, Damage: {DmgAttack}, Weapon Level: {WeaponLevel}");
            Console.WriteLine(UIConfig.General.MsgAbilities);

            if (!abilities.Any())
            {
                Console.WriteLine(UIConfig.General.MsgAbilitiesNone);
            }
            else
            {
                foreach (var ability in abilities.OrderByDescending(a => a.Rarity).ToList())
                {
                    Console.WriteLine($" - {ability.Name} [{ability.Rarity}]");
                }
            }
        }

        public override void TakeTurn(List<ICombatant> allies, List<ICombatant> enemies)
        {
            if (!enemies.Any()) return;

            var target = enemies.First();
            
            if (this is IAbilityUser abilityUser && abilityUser.Abilities.Any())
            {
                Console.WriteLine($"{Name}' turn.");
                Console.WriteLine(UIConfig.General.MenuChooseAttack);
                Console.WriteLine(UIConfig.General.MenuChooseAbility2);
                Console.Write(UIConfig.General.MenuChooseAction);

                if (int.TryParse(Console.ReadLine(), out int input) && input == 2)
                {
                    AbilityMenu.ChooseAbilityToFight(this, target);
                    return;
                }
                Console.WriteLine();
            }
            BasicAttack(target);
        }

        public override void ReceiveDamage(int dmgReceived)
        {
            CurrentHP -= dmgReceived;
            if (CurrentHP < 0)
                CurrentHP = 0;
        }
    }
}
