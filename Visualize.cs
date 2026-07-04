using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace OldSchool
{

    public class Visualize 
    {
        public static void Grid(string title)
        {
            Console.Clear();
            Console.WriteLine("|" + new string('-', (Console.WindowWidth/2-title.Length-1)) + title + new string('-', (Console.WindowWidth/2-title.Length-1)) + "|" );
            
            Console.SetCursorPosition(0, 12);
            Console.WriteLine("|" + new string('-', Console.WindowWidth-(title.Length+3)) + "|");
            
            //Console.SetCursorPosition(0, 20);
            //Console.WriteLine("|" + new string('-', Console.WindowWidth-(title.Length+1)) + "|");
        }
        
        public static void Menu(string[] selectedMenu)
        {
            foreach(string menu in selectedMenu)
            {
                Console.WriteLine($"   {menu}");
            }
        }
    }
}