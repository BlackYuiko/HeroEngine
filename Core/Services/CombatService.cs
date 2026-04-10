using HeroEngine.Core.Models;
using HeroEngine.UI;
using System;
namespace HeroEngine.Core.Services
{
    public static class CombatService
    {
        public static void StartCombat(AHeroes heroChoosed)
        {
            int dmgEnemies = 50;

            Console.WriteLine($"\nCombat starts with {heroChoosed.Name}!");

            while (heroChoosed.CurrentHP > 0)
            {
                Console.WriteLine(UIConfig.CombatNewTurn);

                heroChoosed.Attack();

                Console.WriteLine(UIConfig.CombatEnemyTurn);
                heroChoosed.ReceiveDamage(dmgEnemies);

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
    }
}
