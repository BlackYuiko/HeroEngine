using HeroEngine.Core.Models;
using HeroEngine.UI;
using System;

namespace HeroEngine.Core.Managers
{
    public static class HeroManager
    {
        public static List<AHeroes> Heroes = new List<AHeroes>();

        public static void AddHero(AHeroes hero)
        {
            Heroes.Add(hero);
        }

        public static void ListHeroes()
        {
            if (Heroes.Count == 0)
            {
                Console.WriteLine(UIConfig.NoHeroesToList);
            }
            else
            {
                foreach (var hero in Heroes)
                {
                    Console.WriteLine();
                    hero.Presentation();
                }
            }   
        }

        public static void ChooseHero()
        {
            if (Heroes.Count == 0)
            {
                Console.WriteLine(UIConfig.NoHeroesToCombat);
            }
            else
            {
                //Print the index and the Name of the heroes
                for (int i = 0; i < Heroes.Count; i++)
                {
                    Console.WriteLine($"{i + 1} - {Heroes[i].Name}");
                }

                Console.Write(UIConfig.MenuChooseHero);
                if (int.TryParse(Console.ReadLine(), out int numberHeroInput))
                {
                    if (numberHeroInput > 0 && numberHeroInput <= Heroes.Count)
                    {
                        if(Heroes[numberHeroInput - 1].CurrentHP > 0)
                        {
                            StartCombat(Heroes[numberHeroInput - 1]);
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
        }

        public static void StartCombat(AHeroes heroChoosed)
        {
            int dmgEnemies = 50;

            Console.WriteLine($"\nCombat starts with {heroChoosed.Name}!");

            while (heroChoosed.CurrentHP > 0)
            {
                Console.WriteLine(UIConfig.CombatNewTurn);

                heroChoosed.Attack(); //Hero start the combat attacking

                Console.WriteLine(UIConfig.CombatEnemyTurn);
                heroChoosed.ReceiveDamage(dmgEnemies); //Enemy atack

                if (heroChoosed.CurrentHP > 0) //Verify if the Hero is dead
                {
                    Console.WriteLine(UIConfig.CombatPreesEnter);
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine($"\n{heroChoosed.Name} has died!");
                }
            }
            Console.WriteLine(UIConfig.CombatFinished);
        }
    }
}
