using HeroEngine.Core.Managers;
using HeroEngine.Core.Models;
using HeroEngine.Core.Services;
using System;

namespace HeroEngine.UI
{
    public static class HeroMenu
    {
        public static void CreateHero()
        {
            Console.WriteLine(UIConfig.MenuWarrior);
            Console.WriteLine(UIConfig.MenuMage);
            Console.WriteLine(UIConfig.MenuRogue);
            Console.Write(UIConfig.MenuChooseType);

            string? heroName;
            int heroLevel;

            if (int.TryParse(Console.ReadLine(), out int numberMenuInput))
            {
                if (numberMenuInput >= 1 && numberMenuInput <= 3)
                {
                    do
                    {
                        Console.Write(UIConfig.MenuChooseName);
                        heroName = Console.ReadLine();

                    } while (string.IsNullOrWhiteSpace(heroName));

                    Console.Write(UIConfig.MenuChooseLevel);

                    if (int.TryParse(Console.ReadLine(), out int numberLevelInput) && numberLevelInput >= 2 && numberLevelInput <= 3)
                    {
                        heroLevel = numberLevelInput;
                    }
                    else
                    {
                        heroLevel = 1;
                    }

                    switch (numberMenuInput)
                    {
                        case 1:
                            HeroManager.AddHero(new Warrior(heroName, heroLevel));
                            break;

                        case 2:
                            HeroManager.AddHero(new Mage(heroName, heroLevel));
                            break;

                        case 3:
                            HeroManager.AddHero(new Rogue(heroName, heroLevel));
                            break;
                    }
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

        public static void ListHeroes()
        {
            var heroes = HeroManager.GetHeroes();

            if (heroes.Count == 0)
            {
                Console.WriteLine(UIConfig.NoHeroesToList);
            }
            else
            {
                foreach (var hero in heroes)
                {
                    Console.WriteLine();
                    hero.Presentation();
                }
            }
        }
        public static void ChooseHeroToAsignAbility()
        {
            var heroes = HeroManager.GetHeroes();

            var abilities = AbilityManager.GetAbilities();

            
            if (heroes.Count != 0 && abilities.Count != 0)
            {
                Console.WriteLine();
                for (int i = 0; i < heroes.Count; i++)
                {
                    Console.WriteLine($"{i + 1} - {heroes[i].Name}");
                }

                Console.Write(UIConfig.ChooseHeroToAsignAbility);
                if (int.TryParse(Console.ReadLine(), out int numberHeroInput))
                {
                    if (numberHeroInput > 0 && numberHeroInput <= heroes.Count)
                    {
                        AbilityMenu.AsignAbilityToHero(heroes[numberHeroInput - 1]);
                        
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
                Console.WriteLine(UIConfig.NoHeroesOrHabilities);
            }
        }

        public static void ChooseHeroToFigth()
        {
            var heroes = HeroManager.GetHeroes();

            if (heroes.Count != 0)
            {
                for (int i = 0; i < heroes.Count; i++)
                {
                    Console.WriteLine($"{i + 1} - {heroes[i].Name}");
                }

                Console.Write(UIConfig.MenuChooseHero);
                if (int.TryParse(Console.ReadLine(), out int numberHeroInput))
                {
                    if (numberHeroInput > 0 && numberHeroInput <= heroes.Count)
                    {
                        if (heroes[numberHeroInput - 1].CurrentHP > 0)
                        {
                            CombatService.StartCombat(heroes[numberHeroInput - 1]);
                        }
                        else
                        {
                            Console.WriteLine(UIConfig.HeroIsDead);
                        }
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
                Console.WriteLine(UIConfig.NoHeroesToCombat);
            }
        }
    }
}
