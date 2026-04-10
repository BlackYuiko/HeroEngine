using System;

namespace HeroEngine.UI
{
    public static class UIConfig
    {
        //General
        public const string ErrorNumberInput = "Error! You must introduce a number in the list.";

        //Program.cs
        public const string Welcome = "======WELCOME TO THE ADVENTURE OF THE HEROS OF BYTECROFT======\n";
        public const string MenuHeroEngine = "----HeroEngine----";
        public const string MenuCreateHero = "1. Create a Hero";
        public const string MenuHeroStats = "2. Stats of Heroes";
        public const string MenuCreateAbility = "3. Create an Ability";
        public const string MenuAbilityStats = "4. Stats of Abilities";
        public const string MenuCombat = "5. Combat";
        public const string MenuExit = "0. Exit";
        public const string MenuChooseOption = "Choose an option: ";
        public const string GoodBye = "\nGood Bye!";

        //CreateHero.cs
        public const string MenuWarrior = "\n1. Warrior";
        public const string MenuMage = "2. Mage";
        public const string MenuRogue = "3. Rogue";
        public const string MenuChooseType = "Choose your Hero's type: ";
        public const string MenuChooseName = "Choose your Hero's name: ";
        public const string MenuChooseLevel = "Choose your Hero's level from 1 to 3 (Default: 1): ";

        //HeroManager.cs
        public const string NoHeroesToList = "No heroes created yet.";
        public const string NoHeroesToCombat = "You can not start the combat if you have no heroes!";
        public const string MenuChooseHero = "\nChoose a Hero to start the combat: ";
        public const string HeroIsDead = "Sorry! You can not choose this Hero because it's dead.";
        public const string CombatNewTurn = "\n---------- New Turn ----------";
        public const string CombatEnemyTurn = "\nEnemy attacks!";
        public const string CombatPreesEnter = "Press ENTER for next turn...";
        public const string CombatFinished = "\nCombat finished.";

        //Warrior.cs
        public const string BattleCry = "'FOR THE ABSOLUTE!'";

        public const int WarriorHPPerLevel = 25;
        public const int WarriorArmorPerLevel = 5;
        public const int WarriorDmgPerLevel = 5;
        public const int WarriorBaseHP = 100;
        public const int WarriorBaseArmor = 25;
        public const int WarriorBaseDmg = 20;

        //Mage.cs
        public const int MageHPPerLevel = 15;
        public const int MageManaPerLevel = 15;
        public const int MageDmgPerLevel = 20;

        public const int MageBaseHP = 100;
        public const int MageBaseMana = 25;
        public const int MageBaseDmg = 30;

        //Rogue.cs
        public const int RogueHPPerLevel = 20;
        public const int RogueDmgPerLevel = 10;
        public const double RogueDmgMultiplierPerLevel = 0.1;

        public const int RogueBaseHP = 100;
        public const int RogueBaseDmg = 25;
        public const double RogueBaseDmgMultiplier = 1.3;
    }
}
