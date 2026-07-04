using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading;

namespace OldSchool
{

    public class Battle 
    {
        static Random random = new Random();
        
        public static int maxEnemyHealth = 100;
        static int enemyHealth;
        public static int maxPlayerHealth = 100;
        static int playerHealth;
        static int damage;
        static int potionReward;
        static int potionQuantity;
        public static int maxEnemyDamage = 30;
        public static int maxPlayerDamage = 20;
        public static int maxEnemySkillDamage = 45;
        public static int maxPlayerSkillDamage = 35;
        static int turn; // 1 for player, 0 for enemy
        static int playerTurnCounter;
        static int enemyTurnCounter;
        
        public static void Logic(string[] menus)
        {
            enemyHealth = maxEnemyHealth;
            playerHealth = maxPlayerHealth;
            turn = 0;
            playerTurnCounter = 0;
            enemyTurnCounter = 0;
            
            bool endBattle = false;
            while (!endBattle)
            {
                DrawHealth();
                
                if (enemyHealth <= 0 || playerHealth <= 0)
                {
                    endBattle = true;
                    break;
                }
                
                EvaluateTurn(menus);
                EvaluateMenu(menus);
                
                Console.SetCursorPosition(0, 3);
                Visualize.Menu(menus);
            }
            
            EvaluateBattleResult();
            
            Menus.GameMenu();
        }
        
        static void DrawHealth()
        {
            Console.SetCursorPosition(3, 10);
            Console.Write($"Player HP : {playerHealth} ");
                
            Console.SetCursorPosition(Console.WindowWidth-20, 10);
            Console.Write($"Enemy HP : {enemyHealth} " );    
        }
        
        static void EvaluateTurn(string[] menus1)
        {
            if(turn == 0)
            {
                Console.SetCursorPosition(3, 0);
                Console.Write("Player's turn");
                
                Control.ChosenMenu = Control.ChooseMenu(menus1, 3);
                turn = 1;
                playerTurnCounter++;
            }
            else
            {
                Console.SetCursorPosition(3, 0);
                Console.Write("Enemy's turn-");
                
                Thread.Sleep(2000);
                Control.ChosenMenu = random.Next(3, 6);
                turn = 0;
                enemyTurnCounter++;
            }
        }
        
        static void EvaluateMenu(string[] menus2)
        {
            
            if (Control.ChosenMenu == 3)
            {
                AttackAction();
            }
            else if (Control.ChosenMenu == 4)
            {
                EvaluateSkill(menus2);
            }
            else if (Control.ChosenMenu == 5)
            {
                UseItem(menus2);
            }
            else
            {
                Console.SetCursorPosition(0, 14);
                Console.Write("   Haha.. Loser!                    ");
                Thread.Sleep(1000);
                Menus.GameMenu();
            }
        }
        
        static void EvaluateBattleResult()
        {
            if (enemyHealth <= 0)
            {
                Console.SetCursorPosition(Console.WindowWidth/2, Console.WindowHeight/3);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(" YOU WIN!");
                Console.ForegroundColor = ConsoleColor.White;
                Player.Exp += random.Next(20, 40);
                
                potionQuantity = random.Next(1,3);
                potionReward = random.Next(1,4);
                switch(potionReward)
                {
                    case 1:
                        heal.Quantity += potionQuantity;
                        Console.SetCursorPosition(3, 14);
                        Console.Write($"You got {potionQuantity} heal potion(s)");
                        break;
                    case 2:
                        attBuff.Quantity += potionQuantity;
                        Console.SetCursorPosition(3, 14);
                        Console.Write($"You got {potionQuantity} atk potion(s)");
                        break;
                    default:
                        Console.SetCursorPosition(3, 14);
                        Console.Write($"You got nothing         ");
                        break;
                }
            }
            else 
            {
                Console.SetCursorPosition(Console.WindowWidth/2, Console.WindowHeight/3);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(" YOU LOSE!");
                Console.ForegroundColor = ConsoleColor.White;
                Player.Exp += random.Next(10, 20);
            }
            
            while (Player.Exp >= Player.MaxExp && Player.Level != 10)
            {
                if(Player.Level == 10)
                {
                    Player.Exp = Player.MaxExp;
                    break;
                }
                Player.Level++;
                Player.Exp = Player.Exp - Player.MaxExp;
                Player.MaxExp += 150;
                maxEnemyDamage += 2;
                maxEnemySkillDamage += 6;
                maxPlayerDamage += 3;
                maxPlayerSkillDamage += 7;
                maxPlayerHealth += 15;
                maxEnemyHealth += 25;
            }
            
            GameRecord.Save();
            
            Console.SetCursorPosition(0, 15);
            Console.WriteLine("   Press Any Key to continue...");
            
            Console.ReadKey(true);
        }
        
        static void AttackAction()
        {
            switch(turn)
            {
                case 0:
                    damage = random.Next(10, maxEnemyDamage);
                    playerHealth -= damage;
                    if (playerHealth < 0)
                    {
                        playerHealth = 0;
                    }
                    
                    if (attBuff.Active == true)
                    {
                        attBuff.Active = false;
                        maxEnemyDamage -= 10;
                    }
                    
                    Console.SetCursorPosition(0, 14);
                    Console.WriteLine($"   Enemy dealt {damage} damages             ");
                    break;
                case 1:
                    damage = random.Next(10, maxPlayerDamage);
                    enemyHealth -= damage;
                    if (enemyHealth < 0)
                    {
                        enemyHealth = 0;
                    }
                    
                    if (attBuff.Active == true)
                    {
                        attBuff.Active = false;
                        maxPlayerDamage -= 10;
                    }
                    
                    Console.SetCursorPosition(0, 14);
                    Console.WriteLine($"   Player dealt {damage} damages            ");
                    break;
            }
        }
        
        static void EvaluateSkill(string[] menus3)
        {
            if (turn == 1 && enemyTurnCounter >= 4)
            {
                SkillAction();
                enemyTurnCounter = 0;
            }
            else if (turn == 0 && playerTurnCounter >= 4)
            {
                SkillAction();
                playerTurnCounter = 0;
            }
            else
            {
                SkillNotReady();
                
                Console.SetCursorPosition(0, 3);
                Visualize.Menu(menus3);
            }
        }
        
        static void SkillAction()
        {
            switch(turn)
            {
                case 0:
                    damage = random.Next(20, maxEnemySkillDamage);
                    playerHealth -= damage;
                    if (playerHealth < 0)
                    {
                        playerHealth = 0;
                    }
                    Console.SetCursorPosition(0, 14);
                    Console.WriteLine($"   Enemy dealt {damage} damages             ");
                    break;
                case 1:
                    damage = random.Next(20, maxPlayerSkillDamage);
                    enemyHealth -= damage;
                    if (enemyHealth < 0)
                    {
                        enemyHealth = 0;
                    }
                    
                    Console.SetCursorPosition(0, 14);
                    Console.WriteLine($"   Player dealt {damage} damages           ");
                    break;
            }
        }
        
        static void SkillNotReady()
        {
            Console.SetCursorPosition(0, 14);
            Console.WriteLine($"   Skill can't be used right now.");
            
            if (turn == 1)
            {
                enemyTurnCounter--;
                turn = 0;
            }
            else
            {
                playerTurnCounter--;
                turn = 1;
            }
        }
        
        public static Items heal = new Items(1);
        public static Items attBuff = new Items(1);
            
        public static void UseItem(string[] menus5)
        {
            string[] items = new string[] {
                $"Heal Potion x{heal.Quantity}",
                $"Atk Potion x{attBuff.Quantity}",
                "Cancel",
                "   "
            };
            
            Console.SetCursorPosition(0, 3);
            Visualize.Menu(items);
            
            if (turn == 1)
            {
                Control.ChosenMenu = Control.ChooseMenu(items, 3);
            }
            else
            {
                Control.ChosenMenu = random.Next(3, 4);
                Thread.Sleep(2000);
            }
            if (Control.ChosenMenu == 3)
            {
                switch(turn)
                {
                    case 0:
                        enemyHealth = heal.ItemEffect(random.Next(20, 25), enemyHealth);
                        if (enemyHealth > 100)
                        {
                            enemyHealth = 100;
                        }
                        
                        Console.SetCursorPosition(0, 14);
                        Console.Write("   Enemy used heal potion           ");
                        Thread.Sleep(2000);
                        enemyTurnCounter++;
                        break;
                    case 1:
                        if (heal.Quantity > 0)
                        {
                            playerHealth = heal.ItemEffect(random.Next(15,25), playerHealth);
                            heal.Quantity--;
                            if (playerHealth > 100)
                            {
                                playerHealth = 100;
                            }
                            
                            Console.SetCursorPosition(0, 14);
                            Console.Write("   Player used heal potion          ");
                            
                        }
                        else
                        {
                            heal.Quantity = 0;
                            if (turn == 1)
                            {
                                turn = 0;
                            }
                            else
                            {
                                turn = 1;
                            }
                        }
                        break;
                }
                
                Console.Clear();
                Visualize.Grid("Battle");
            }
            else if (Control.ChosenMenu == 4)
            {
                switch(turn)
                {
                    case 0:
                        maxEnemyDamage = attBuff.ItemEffect(10, maxEnemyDamage);
                        
                        Console.SetCursorPosition(0, 14);
                        Console.Write("   Enemy used atk potion            ");
                        Thread.Sleep(2000);
                        attBuff.Active = true;
                        break;
                    case 1:
                        if (attBuff.Quantity > 0)
                        {
                            maxPlayerDamage = attBuff.ItemEffect(10, maxPlayerDamage); 
                            attBuff.Quantity--;
                           
                            Console.SetCursorPosition(0, 14);
                            Console.Write("   Player used heal potion              ");
                            attBuff.Active = true;
                        }
                        else
                        {
                            attBuff.Quantity = 0;
                            if (turn == 1)
                            {
                                turn = 0;
                            }
                            else
                            {
                                turn = 1;
                            }
                        }
                        break;
                }
                
                Console.Clear();
                Visualize.Grid("Battle");
            }
            else
            {
                Thread.Sleep(1000);
                Console.Clear();
                Visualize.Grid("Battle");
                if (turn == 1)
                {
                    turn = 0;
                }
                else
                {
                    turn = 1;
                }
            }
            
        }
    }
}