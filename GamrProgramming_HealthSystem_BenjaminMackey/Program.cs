using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Threading;

namespace GamrProgramming_HealthSystem_BenjaminMackey
{
    internal class Program
    {
        
        static int health;
        static string healthStatus;
        static int shield;
        static int lives;

        static int xp;
        static int level = 1;

        //local supporting stuff
        static string[] healthStatuses = { "Imminent Danger", "Badly Hurt", "Hurt", "Heathy", "Perfect Health" };
        static void UnitTestHealthSystem()
        {
            Debug.WriteLine("Unit testing Health System started...");

            // TakeDamage()

            // TakeDamage() - only shield
            shield = 100;
            health = 100;
            lives = 3;
            TakeDamage(10);
            Debug.Assert(shield == 90);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // TakeDamage() - shield and health
            shield = 10;
            health = 100;
            lives = 3;
            TakeDamage(50);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 60);
            Debug.Assert(lives == 3);

            // TakeDamage() - only health
            shield = 0;
            health = 50;
            lives = 3;
            TakeDamage(10);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 40);
            Debug.Assert(lives == 3);

            // TakeDamage() - health and lives
            shield = 0;
            health = 10;
            lives = 3;
            TakeDamage(25);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 0);
            Debug.Assert(lives == 3);

            // TakeDamage() - shield, health, and lives
            shield = 5;
            health = 100;
            lives = 3;
            TakeDamage(110);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 0);
            Debug.Assert(lives == 3);

            // TakeDamage() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            TakeDamage(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // Heal()

            // Heal() - normal
            shield = 0;
            health = 90;
            lives = 3;
            Heal(5);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 95);
            Debug.Assert(lives == 3);

            // Heal() - already max health
            shield = 90;
            health = 100;
            lives = 3;
            Heal(5);
            Debug.Assert(shield == 90);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // Heal() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            Heal(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // RegenerateShield()

            // RegenerateShield() - normal
            shield = 50;
            health = 100;
            lives = 3;
            RegenerateShield(10);
            Debug.Assert(shield == 60);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // RegenerateShield() - already max shield
            shield = 100;
            health = 100;
            lives = 3;
            RegenerateShield(10);
            Debug.Assert(shield == 100);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // RegenerateShield() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            RegenerateShield(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // Revive()

            // Revive()
            shield = 0;
            health = 0;
            lives = 2;
            Revive();
            Debug.Assert(shield == 100);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 1);

            Debug.WriteLine("Unit testing Health System completed.");
            Console.Clear();
        }

        static void UnitTestXPSystem()
        {
            Debug.WriteLine("Unit testing XP / Level Up System started...");

            // IncreaseXP()

            // IncreaseXP() - no level up; remain at level 1
            xp = 0;
            level = 1;
            IncreaseXP(10);
            Debug.Assert(xp == 10);
            Debug.Assert(level == 1);

            // IncreaseXP() - level up to level 2 (costs 100 xp)
            xp = 0;
            level = 1;
            IncreaseXP(105);
            Debug.Assert(xp == 5);
            Debug.Assert(level == 2);

            // IncreaseXP() - level up to level 3 (costs 200 xp)
            xp = 0;
            level = 2;
            IncreaseXP(210);
            Debug.Assert(xp == 10);
            Debug.Assert(level == 3);

            // IncreaseXP() - level up to level 4 (costs 300 xp)
            xp = 0;
            level = 3;
            IncreaseXP(315);
            Debug.Assert(xp == 15);
            Debug.Assert(level == 4);

            // IncreaseXP() - level up to level 5 (costs 400 xp)
            xp = 0;
            level = 4;
            IncreaseXP(499);
            Debug.Assert(xp == 99);
            Debug.Assert(level == 5);

            Debug.WriteLine("Unit testing XP / Level Up System completed.");
            Console.Clear();
        }


        static void ResetGame()
        {
            health = 100;
            healthStatus = GetHealthStatus();
            shield = 100;
            lives = 3;

            xp = 0;
            level = 1;
        }

        //utility stuff
        static string GetHealthStatus()
        {
            if (health == 100) return healthStatuses[4];
            else if (health > 75) return healthStatuses[3];
            else if (health > 50) return healthStatuses[2];
            else if(health > 10) return healthStatuses[1];
            else return healthStatuses[0];
            //^^yandere dev type coding, cant be bothered to do anything fance with datatables and ranges

        }

        static int Clamp(int num, int max, int min)
        {
            if (num > max) return max;
            else if (num < min) return min;
            else return num;
        }

        //---------------------------

        static void Revive()
        {
            Console.WriteLine("New Game");
            health = 100;
            shield = 100;
            lives -= 1;
            if(lives == 0)
            {
                ResetGame();
            }
        }
        static void TakeDamage(int damage)
        {
            int remainingDamageToTake = damage;
            //shield damage
            int shieldDamage = Clamp(remainingDamageToTake, shield, 0);
            shield -= shieldDamage;
            remainingDamageToTake -= Clamp(shieldDamage, int.MaxValue, 0);
            //health
            health -= Clamp(remainingDamageToTake, health, 0);
           

            healthStatus = GetHealthStatus();
        }

        static void RegenerateShield(int toRegen)
        {
            shield = Clamp(shield + Clamp(toRegen, 100, 0), 100, 0);
            healthStatus = GetHealthStatus();
        }

        static void Heal(int toHeal)
        {
            if(toHeal < 0)
            {
                Console.WriteLine("You cant heal a negative value!");
                return;
            }
            health = Clamp(health + toHeal, 100, 0);
            healthStatus = GetHealthStatus();
        }
        static  void ShowHUD()
        {
            healthStatus = GetHealthStatus();
            Console.Write("Your Stats are: \nLives: ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"{lives} ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"Health: ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"{health}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($" ;{healthStatus} \nShield: ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write($"{shield}\n");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"Level: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(level);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($" XP until Next Level: ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{((level + 1) * 100 - 100) -xp}");
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void IncreaseXP(int newXp)
        {
            while (newXp > 0)
            {
                int takenXp = Clamp(newXp, (level + 1) * 100 - 100, 0);
                if (takenXp >= (level + 1) * 100 - 100)
                {
                    level++;
                    newXp -= takenXp;
                }
                else
                {
                    xp = takenXp;
                    break;
                }
            }
           
        }

   
        static void Main(string[] args)
        {
           
            
            UnitTestHealthSystem();
            UnitTestXPSystem();
            Thread.Sleep(1000);
            healthStatus = GetHealthStatus();
            // showcase TakeDamage() modifies health
            ResetGame();
            Thread.Sleep(1000);
            ShowHUD();
            Thread.Sleep(1000);
            TakeDamage(50);
            Thread.Sleep(1000);
            ShowHUD();
            Thread.Sleep(1000);
            TakeDamage(150);
            Thread.Sleep(1000);
            ShowHUD();
            Thread.Sleep(1000);
            Revive();
            Thread.Sleep(1000);
            ShowHUD();
            Thread.Sleep(1000);

            // showcase TakeDamage() error checks
            ResetGame();
            Thread.Sleep(1000);
            ShowHUD();
            Thread.Sleep(1000);
            TakeDamage(-10);
            Thread.Sleep(1000);
            ShowHUD();
        }
    }
}
