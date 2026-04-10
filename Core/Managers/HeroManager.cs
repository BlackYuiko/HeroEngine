using HeroEngine.Core.Models;
using HeroEngine.Core.Services;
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

        public static List<AHeroes> GetHeroes()
        {
            return Heroes;
        }
    }
}
