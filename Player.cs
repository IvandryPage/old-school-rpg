using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace OldSchool
{

    public class Player
    {
           public static string Nickname = "";
           public static int Level;
           public static int Exp;
           public static int MaxExp = 50;
           public static int TotalBattle;
           
           public static void GetNickname()
           {
               Console.SetCursorPosition(Console.WindowWidth/2-20, 3);
               Console.Write("Enter your nickname : ");
               string nickname = Console.ReadLine();
               
               Nickname = nickname;
           }
    }
}