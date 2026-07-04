using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace OldSchool
{

    public class GameRecord 
    {
        public static void Save()
        {
            TextWriter writer = new StreamWriter("OldSchoolSaveFile.txt");
            writer.WriteLine(Player.Nickname);
            writer.WriteLine(Player.Level);
            writer.WriteLine(Player.Exp);
            writer.WriteLine(Player.MaxExp);
            writer.WriteLine(Player.TotalBattle);
            writer.WriteLine(Battle.heal.Quantity);
            writer.WriteLine(Battle.attBuff.Quantity);
            writer.WriteLine(Battle.maxEnemyDamage);
            writer.WriteLine(Battle.maxPlayerDamage);
            writer.WriteLine(Battle.maxEnemySkillDamage);
            writer.WriteLine(Battle.maxPlayerSkillDamage);
            writer.WriteLine(Battle.maxEnemyHealth);
            writer.WriteLine(Battle.maxPlayerHealth);
            
            writer.Close();
        }
        
        public static void Load()
        {
            TextReader reader = new StreamReader("OldSchoolSaveFile.txt");
            string aNick = reader.ReadLine();
            string aLevel = reader.ReadLine();
            string aExp = reader.ReadLine();
            string aMaxExp = reader.ReadLine();
            string aTotalBattle = reader.ReadLine();
            string aHealQuantity = reader.ReadLine();
            string aAttBuffQuantity = reader.ReadLine();
            string aMaxEnemyDamage = reader.ReadLine();
            string aMaxPlayerDamage = reader.ReadLine();
            string aMaxEnemySkillDamage = reader.ReadLine();
            string aMaxPlayerSkillDamage = reader.ReadLine();
            string aEnemyHealth = reader.ReadLine();
            string aPlayerHealth = reader.ReadLine();
            
            Player.Nickname = aNick;
            Player.Level = Convert.ToInt32(aLevel);
            Player.Exp = Convert.ToInt32(aExp);
            Player.MaxExp = Convert.ToInt32(aMaxExp);
            Player.TotalBattle = Convert.ToInt32(aTotalBattle);
            Battle.heal.Quantity = Convert.ToInt32(aHealQuantity);
            Battle.attBuff.Quantity = Convert.ToInt32(aAttBuffQuantity);
            Battle.maxEnemyDamage = Convert.ToInt32(aMaxEnemyDamage);
            Battle.maxPlayerDamage = Convert.ToInt32(aMaxPlayerDamage);
            Battle.maxEnemySkillDamage = Convert.ToInt32(aMaxEnemySkillDamage);
            Battle.maxPlayerSkillDamage = Convert.ToInt32(aMaxPlayerSkillDamage);
            Battle.maxEnemyHealth = Convert.ToInt32(aEnemyHealth);
            Battle.maxPlayerHealth = Convert.ToInt32(aPlayerHealth);
            
            reader.Close();
        }
    }
}