using HeroEngine.Core.Managers;
using HeroEngine.UI;

namespace HeroEngine
{
    public class Program
    {
        public static void Main()
        {
            bool exit = false;

            Console.WriteLine(UIConfig.Welcome);

            do
            {
                Console.WriteLine(UIConfig.MenuHeroEngine);
                Console.WriteLine(UIConfig.MenuCreateHero);
                Console.WriteLine(UIConfig.MenuStats);
                Console.WriteLine(UIConfig.MenuCombat);
                Console.WriteLine(UIConfig.MenuExit);
                Console.Write(UIConfig.MenuChooseOption);


                if (int.TryParse(Console.ReadLine(), out int numberMenuInput))
                {
                    if (numberMenuInput >= 0 && numberMenuInput <= 3)
                    {
                        if (numberMenuInput == 0)
                        {
                            exit = true;
                            Console.Write(UIConfig.GoodBye);
                        }
                        else if (numberMenuInput == 1)
                        {
                            
                            CreateHero.CreateHeroMenu();
                        }
                        else if (numberMenuInput == 2)
                        {
                            HeroManager.ListHeroes();
                        }
                        else
                        {
                            HeroManager.ChooseHero();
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
                Console.WriteLine();

            } while (!exit);
        }
    }
}
    


