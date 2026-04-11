using HeroEngine.Core.Enums;
using HeroEngine.Core.Managers;
using HeroEngine.Core.Models;
using HeroEngine.Interfaces;
using System;

namespace HeroEngine.UI
{
    public static class AbilityMenu
    {
        public static void CreateAbility()
        {
            string abilityName = GetAbilityName();
            int typeInput = GetAbilityTypeInput();
            int rarityInput = GetAbilityRarityInput();

            AbilityType type = MapAbilityType(typeInput);
            AbilityRarity rarity = MapAbilityRarity(rarityInput);

            int manaCost = (int)(UIConfig.BaseManaCost * Ability.GetRarityMultiplier(rarity));

            AbilityManager.AddAbility(new Ability(abilityName, manaCost, type, rarity));
        }

        public static void ListAbilities()
        {
            var abilities = AbilityManager.GetAbilities();

            if (abilities.Count == 0)
            {
                Console.WriteLine(UIConfig.NoAbilitiesToList);
            }
            else
            {
                foreach (var ability in abilities.OrderByDescending(a => a.Rarity).ToList())
                {
                    Console.WriteLine();
                    ability.AbilityPresentation();
                }
            }
        }

        public static void AsignAbilityToHero(AHeroes hero)
        {
            if (hero is IAbilityUser abilityUser)
            {
                var abilities = AbilityManager.GetAbilities();

                Console.WriteLine();
                for (int i = 0; i < abilities.Count; i++)
                {
                    Console.WriteLine($"{i + 1} - {abilities[i].Name}");
                }

                Console.Write(UIConfig.MenuChooseAbility);
                if (int.TryParse(Console.ReadLine(), out int numberAbilityInput))
                {
                    if (numberAbilityInput > 0 && numberAbilityInput <= abilities.Count)
                    {
                        abilityUser.AddAbility(abilities[numberAbilityInput - 1]);
                    }
                    else
                    {
                        Console.WriteLine(UIConfig.ErrorNumberInput);
                    }
                }
                else
                {
                    Console.WriteLine(UIConfig.ErrorNumberInput);
                }
                
            }
            else
            {
                Console.WriteLine(UIConfig.HeroCantHabilities);
            }
        }

        public static void ChooseAbilityToFight(AHeroes hero)
        {
            if (hero is not IAbilityUser abilityUser)
            {
                Console.WriteLine(UIConfig.CantUseHabilities);
                return;
            }

            var abilities = abilityUser.Abilities;

            if (abilities.Count == 0)
            {
                Console.WriteLine(UIConfig.NoAbilitiesEquiped);
                return;
            }

            Console.WriteLine();
            for (int i = 0; i < abilities.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {abilities[i].Name}");
            }
            Console.Write(UIConfig.MenuChooseHability);

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 || choice > abilities.Count)
            {
                Console.WriteLine(UIConfig.ErrorNumberInput);
                return;
            }

            var selectedAbility = abilities[choice - 1];

            abilityUser.UseAbility(selectedAbility);
        }

        private static string GetAbilityName()
        {
            string? name;

            do
            {
                Console.Write(UIConfig.MenuAbilityName);
                name = Console.ReadLine();

                bool alreadyExists = AbilityManager.GetAbilities().Any(a => a.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

                if (alreadyExists)
                {
                    Console.WriteLine(UIConfig.NameAlreadyExist);
                    name = null;
                }

            } while (string.IsNullOrWhiteSpace(name));

            return name;
        }

        private static int GetAbilityTypeInput()
        {
            int input;
            bool valid;

            do
            {
                Console.WriteLine(UIConfig.MenuAbilityAttack);
                Console.WriteLine(UIConfig.MenuAbilityDefense);
                Console.WriteLine(UIConfig.MenuAbilityHealing);
                Console.WriteLine(UIConfig.MenuAbilitySupport);
                Console.Write(UIConfig.MenuAbilityType);

                valid = int.TryParse(Console.ReadLine(), out input)
                        && input >= 1 && input <= 4;

                if (!valid)
                {
                    Console.WriteLine(UIConfig.ErrorNumberInput);
                }

            } while (!valid);

            return input;
        }

        private static int GetAbilityRarityInput()
        {
            int input;
            bool valid;

            do
            {
                Console.WriteLine(UIConfig.MenuAbilityCommon);
                Console.WriteLine(UIConfig.MenuAbilityRare);
                Console.WriteLine(UIConfig.MenuAbilityEpic);
                Console.WriteLine(UIConfig.MenuAbilityLegendary);
                Console.Write(UIConfig.MenuAbilityRarity);

                valid = int.TryParse(Console.ReadLine(), out input)
                        && input >= 1 && input <= 4;

                if (!valid)
                {
                    Console.WriteLine(UIConfig.ErrorNumberInput);
                }

            } while (!valid);

            return input;
        }

        private static AbilityType MapAbilityType(int input)
        {
            return input switch
            {
                1 => AbilityType.Attack,
                2 => AbilityType.Defense,
                3 => AbilityType.Healing,
                4 => AbilityType.Support,
                _ => AbilityType.Attack
            };
        }

        private static AbilityRarity MapAbilityRarity(int input)
        {
            return input switch
            {
                1 => AbilityRarity.Common,
                2 => AbilityRarity.Rare,
                3 => AbilityRarity.Epic,
                4 => AbilityRarity.Legendary,
                _ => AbilityRarity.Common
            };
        }
    }
}
