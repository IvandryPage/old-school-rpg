using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace OldSchool
{

    public class Control 
    {
        public static ConsoleKeyInfo keyInfo;
        public static int ChosenMenu;
        
        public static int ChooseMenu(string[] options, int y)
        {
            int x = 0;
            int firstLine = y;
            int endLine = options.Length+2;
            
            y = firstLine;
            int i = 0;
            
            //Console.CursorVisible = False;
            
            Console.SetCursorPosition(x, y);
            Console.Write(">");
            do
            {
                keyInfo = Console.ReadKey(true);
                
                if (keyInfo.Key == ConsoleKey.W || keyInfo.Key == ConsoleKey.UpArrow)
                {
                    if (y != firstLine)
                    {
                        Console.SetCursorPosition(x, y);
                        Console.Write("   " + options[i]);
                        y--;
                        Console.SetCursorPosition(x, y);
                        Console.Write(">");
                        i--;
                    }
                }
                else if (keyInfo.Key == ConsoleKey.S || keyInfo.Key == ConsoleKey.DownArrow)
                {
                    if (y != endLine)
                    {
                        Console.SetCursorPosition(x, y);
                        Console.Write("   " + options[i]);
                        y++;
                        Console.SetCursorPosition(x, y);
                        Console.Write(">");
                        i++;
                    }
                }
            }while (keyInfo.Key != ConsoleKey.E && keyInfo.Key != ConsoleKey.Enter);
            
            return y;
        }
    }
}