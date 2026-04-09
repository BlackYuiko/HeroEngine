using HeroEngine.Core.Managers;
using HeroEngine.Core.Models;
using System;

namespace HeroEngine.UI
{
    public class CreateHero
    {
        public static void CreateHeroMenu()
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

                    } while (heroName == "");

                    Console.Write(UIConfig.MenuChooseLevel);

                    if (int.TryParse(Console.ReadLine(), out int numberLevelInput))
                    {
                        if (numberLevelInput >= 2 && numberLevelInput <= 3)
                        {
                            heroLevel = numberLevelInput;
                        }
                        else
                        {
                            heroLevel = 1;
                        }
                    }
                    else
                    {
                        heroLevel = 1;
                    }


                    if (numberMenuInput == 1) //Warrior
                    {
                        Warrior warro = new Warrior(heroName, heroLevel);
                        HeroManager.AddHero(warro);

                    }
                    else if (numberMenuInput == 2) //Mage
                    {
                        Mage gale = new Mage(heroName, heroLevel);
                        HeroManager.AddHero(gale);

                    }
                    else if (numberMenuInput == 3) //Rogue
                    {
                        Rogue astarion = new Rogue(heroName, heroLevel);
                        HeroManager.AddHero(astarion);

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
}
