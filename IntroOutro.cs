using System;
using System.Threading;
using System.IO;

namespace OldSchool
{
    public class IntroOutro
    {
        public static void StartIntro()
        {
            string[] intro = new String[7] {
                "___            ___  ______   _         ______    ______    __      __    ______   _",
                "\\  \\    /\\    /  / |  ____| | |       |  ____|  |  __  |  |  \\    /  |  |  ____| | |",
                " \\  \\  /  \\  /  /  | |____  | |       | |       | |  | |  |   \\  /   |  | |____  | |",
                "  \\  \\/    \\/  /   |  ____| | |       | |       | |  | |  | |\\ \\/ /| |  |  ____| |_|",
                "   \\    /\\    /    | |____  | |_____  | |____   | |__| |  | | \\__/ | |  | |____   _",
                "    \\__/  \\__/     |______| |_______| |______|  |______|  |_|      |_|  |______| |_|",
                "\n                                                                       Loading"
            };
            
            
            for (int i = 0; i < intro.Length; i++)
            {
                foreach(char introChar in intro[i])
                {
                    Console.Write(introChar);
                }
                Console.WriteLine();
            }
            
            Console.SetCursorPosition(intro[6].Length, 7);
            for(int i = 0; i < 3; i++)
            {
                Console.Write(".");
                Thread.Sleep(1500);
            }
            
            try
            {
                GameRecord.Load();
            }
            catch (FileNotFoundException)
            {
                GameRecord.Save();
            }
        }
    }
}