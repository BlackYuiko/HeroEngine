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
                Console.WriteLine(UIConfig.MenuHeroStats);
                Console.WriteLine(UIConfig.MenuCreateAbility);
                Console.WriteLine(UIConfig.MenuAbilityStats);
                Console.WriteLine(UIConfig.MenuAsignAbilityToHero);
                Console.WriteLine(UIConfig.MenuCombat);
                Console.WriteLine(UIConfig.MenuExit);
                Console.Write(UIConfig.MenuChooseOption);

                if (int.TryParse(Console.ReadLine(), out int numberMenuInput))
                {
                    switch (numberMenuInput)
                    {
                        case 0:
                            exit = true;
                            Console.Write(UIConfig.GoodBye);
                            break;

                        case 1:
                            HeroMenu.CreateHero();
                            break;

                        case 2:
                            HeroMenu.ListHeroes();
                            break;

                        case 3:
                            AbilityMenu.CreateAbility();
                            break;

                        case 4:
                            AbilityMenu.ListAbilities();
                            break;
                        case 5:
                            HeroMenu.ChooseHeroToAsignAbility();
                            break;

                        case 6:
                            HeroMenu.ChooseHeroToFigth();
                            break;

                        default:
                            Console.WriteLine(UIConfig.ErrorNumberInput);
                            break;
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
    


