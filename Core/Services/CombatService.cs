using HeroEngine.Core.Models;
using HeroEngine.UI;
using System;

namespace HeroEngine.Core.Services
{
    public static class CombatService
    {
        public static void StartCombat(AHeroes heroChoosed)
        {
            Console.WriteLine($"\nCombat starts with {heroChoosed.Name}!");

            while (heroChoosed.CurrentHP > 0)
            {
                Console.WriteLine(UIConfig.CombatNewTurn);

                PlayerTurn(heroChoosed);

                
                EnemyTurn(heroChoosed);

                if (heroChoosed.CurrentHP > 0)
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
        private static void PlayerTurn(AHeroes hero)
        {
            Console.WriteLine("1. Basic attack");
            Console.WriteLine("2. Use ability");
            Console.Write("Choose action [Default: 1]: ");

            if (int.TryParse(Console.ReadLine(), out int input))
            {
                switch (input)
                {
                    case 2:
                        AbilityMenu.ChooseAbilityToFight(hero);
                        break;
                    default:
                        hero.Attack();
                        break;
                }
            }
            else
            {
                hero.Attack();
            }
        }

        private static void EnemyTurn(AHeroes heroChoosed)
        {
            int dmgEnemies = 10;

            Console.WriteLine(UIConfig.CombatEnemyTurn);
            heroChoosed.ReceiveDamage(dmgEnemies);
        }
    }
}
