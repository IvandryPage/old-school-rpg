using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace OldSchool
{

    public class Menus
    {

        public static void MainMenu()
        {
            string[] mainMenu = new string[] {
                "Start Game",
                "Credits",
                "Exit"
            };

            Visualize.Grid("Old School");

            Console.SetCursorPosition(0, 3);
            Visualize.Menu(mainMenu);

            Console.SetCursorPosition(0, 14);
            Console.WriteLine("   Use W or Up Arrow to move the cursor up.\n   Use S or Down Arrow to move the cursor down.\n   Press E or Enter to Choose ");

            Control.ChosenMenu = Control.ChooseMenu(mainMenu, 3);

            if (Control.ChosenMenu == 3)
            {
                GameMenu();
            }
            else if (Control.ChosenMenu == 4)
            {
                Credits();
            }
            else
            {
                Environment.Exit(0);
            }

        }

        public static void Credits()
        {
            Visualize.Grid("Credits");
            Console.SetCursorPosition(0, 4);
            Console.WriteLine("			Created by @ivandrypage");

            Console.SetCursorPosition(0, 14);
            Console.WriteLine("   Press Any Key to continue...");

            Console.ReadKey(true);
            MainMenu();
        }


        public static void GameMenu()
        {

            if (Player.Nickname == "")
            {
                Player.GetNickname();
                GameRecord.Save();
            }

            string[] startGameMenu = new string[] {
                "Start Battle",
                "Character Info",
                "Back to Main Menu"
            };

            Visualize.Grid("Game-On");

            Console.SetCursorPosition(0, 3);
            Visualize.Menu(startGameMenu);

            Control.ChosenMenu = Control.ChooseMenu(startGameMenu, 3);

            if (Control.ChosenMenu == 3)
            {
                BattleMenu();
            }
            else if (Control.ChosenMenu == 4)
            {
                CharInfo();
            }
            else
            {
                MainMenu();
            }
        }

        public static void CharInfo()
        {
            GameRecord.Load();

            string[] charInfo = new string[] {
                $"Nickname			: {Player.Nickname} ",
                $"Level			: {Player.Level}",
                $"Exp			: {Player.Exp}/{Player.MaxExp}",
                $"Total Battle	: {Player.TotalBattle}",
            };

            Visualize.Grid("Character Info");

            Console.SetCursorPosition(0, 3);
            Visualize.Menu(charInfo);

            Console.SetCursorPosition(0, 14);
            Console.WriteLine("   Press Any Key to continue...");

            Console.ReadKey(true);
            GameMenu();
        }

        public static void BattleMenu()
        {
            Player.TotalBattle++;

            string[] battleMenu = new string[] {
                "Attack",
                "Skill",
                "Items",
                "Run"
            };

            Visualize.Grid("Battle");

            Console.SetCursorPosition(0, 3);
            Visualize.Menu(battleMenu);

            Battle.Logic(battleMenu);

            GameRecord.Save();
        }

    }
}
