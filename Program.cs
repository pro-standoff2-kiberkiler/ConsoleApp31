using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp31
{
    class Program
    {
        static int playerHP;
        static int maxHP;
        static int gold;
        static int zelye;
        static int arrows;
        static int MINdamage = 10;
        static int MAXddamage = 20;

        static Random random = new Random();

        static void Main()
        {
            InitializeGame();
            StartGame();
        }

        static void InitializeGame()
        {
            playerHP = 100;
            maxHP = 100;
            gold = 10;
            zelye = 2;
            arrows = 5;
            Console.WriteLine("______________________");
            Console.WriteLine("|        КВЕСТ       |");
            Console.WriteLine("|____________________|");
            Console.WriteLine();

            ShowStats();
        }

        static void StartGame()
        {
            for(int i = 1; i <= 15; i++)
            {
                if ( playerHP <= 0)
                {
                    EndGame(false);
                    return;
                }

                Console.WriteLine($"\n---Комната {i} ---");
                if (i == 15)
                {
                    FightBoss();
                    return;
                }
                ProcessRoom(i);
            }
        }
        static void ProcessRoom(int roomNumber)
        {
            int evenType = random.Next(1, 9);
            switch (evenType)
            {
                case 1:
                    FightMonsters(random.Next(20, 51), random.Next(5, 16));
                    break;
                case 2:
                    TriggerTrap();
                    break;
                case 3:
                    OpenChest(false);
                    break;
                case 4:
                    OpenChest(true);
                    break;
                case 5:
                    VisitMerchant();
                    break;
                case 6:
                    VisitAltar();
                    break;
                case 7:
                    MeetDarkMage();
                    break;
                case 8:
                    SpecialEvent();
                    break;
            }
        }
        static void FightMonsters(int monsterHP, int monsterAttac)
        {
            Console.WriteLine($"Монстр! НР: {monsterHP}, Атака {monsterAttac}");
            while (monsterHP > 0 && playerHP > 0)

            {
                Console.WriteLine("1 - Меч, 2 - Лук, 3 - Зелье");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    int damage = random.Next(MINdamage, MAXddamage + 1);
                    monsterHP -= damage;
                    Console.WriteLine($"Вы нанесли {damage} урона");
                }
                else if (choice == "2" && arrows > 0)
                {
                    int damage = random.Next(5, 16);
                    arrows--;
                    monsterHP -= damage;
                    Console.WriteLine($"Выстрел! Урон: {damage}");
                }
                else if (choice == "3")
                {
                    UsePotion();
                    continue;
                }

                if (monsterHP > 0)
                {
                    playerHP -= monsterAttac;
                    Console.WriteLine($"Монстр атакует! -{monsterAttac} HP");
                }
                ShowStats();
            }
            if (playerHP > 0)
            {
                int reward = random.Next(5, 16);
                gold += reward;
                Console.WriteLine($"Монстр побежден! Получено {reward} золота.");
                Console.WriteLine("Нажмите чтобы перейти в следующую комнату");
                Console.ReadKey();
            }
        }

        static void TriggerTrap()
        {
            int damage = random.Next(5, 21);
            playerHP -= damage;
            Console.WriteLine($"Ловушка! Вы потеряли {damage} HP.");
            ShowStats();
            Console.WriteLine("Нажмите чтобы перейти в следующую комнату");
            Console.ReadKey();

        }

        static void OpenChest(bool cursed)
        {
            int rewardGold = random.Next(5, 16);
            gold += rewardGold;

            if (!cursed)
            {
                int bonus = random.Next(1, 4);
                if (bonus == 1)
                {
                    zelye++;
                    Console.WriteLine("В сундуке зелье!");
                }
                else
                {
                    arrows += 3;
                    Console.WriteLine("В сундуке 3 стрелы!");
                }
            }
            else
            {
                if (random.Next(0, 2) == 0)
                {
                    maxHP -= 10;
                    if (playerHP > maxHP) playerHP = maxHP;
                    Console.WriteLine("Проклятие! Максимальное HP уменьшено на 10.");
                }
            }

            Console.WriteLine($"Получено {rewardGold} золота.");
            ShowStats();
            Console.WriteLine("Нажмите чтобы перейти в следующую комнату");
            Console.ReadKey();

        }

        static void VisitMerchant()
        {
            Console.WriteLine("Торговец:");
            Console.WriteLine("1 - Зелье (10 золота)");
            Console.WriteLine("2 - 3 стрелы (5 золота)");

            string choice = Console.ReadLine();

            if (choice == "1" && gold >= 10)
            {
                gold -= 10;
                zelye++;
            }
            else if (choice == "2" && gold >= 5)
            {
                gold -= 5;
                arrows += 3;
            }

            ShowStats();
        }

        static void VisitAltar()
        {
            if (gold < 10)
            {
                Console.WriteLine("Недостаточно золота.");
                return;
            }

            Console.WriteLine("Алтарь:");
            Console.WriteLine("1 - +5 к урону меча");
            Console.WriteLine("2 - Восстановить 20 HP");

            string choice = Console.ReadLine();

            gold -= 10;

            if (choice == "1")
            {
                MINdamage += 5;
                MAXddamage += 5;
            }
            else if (choice == "2")
            {
                playerHP += 20;
                if (playerHP > maxHP) playerHP = maxHP;
            }

            ShowStats();
            Console.WriteLine("Нажмите чтобы перейти в следующую комнату");
            Console.ReadKey();

        }

        static void MeetDarkMage()
        {
            if (playerHP < 10)
            {
                Console.WriteLine("Маг исчезает...");
                return;
            }

            Console.WriteLine("Пожертвовать 10 HP за 2 зелья и 5 стрел? (y/n)");
            string choice = Console.ReadLine();
            if (choice.ToLower() == "y")
            {
                playerHP -= 10;
                zelye += 2;
                arrows += 5;
            }

            ShowStats();
            Console.WriteLine("Нажмите чтобы перейти в следующую комнату");
            Console.ReadKey();
        }

        static void SpecialEvent()
        {
            Console.WriteLine("Загадка: Сколько будет 7 * 6?");
            string answer = Console.ReadLine();

            if (answer == "42")
            {
                Console.WriteLine("Верно! +10 золота.");
                gold += 10;
            }
            else
            {
                Console.WriteLine("Неверно! -5 HP.");
                playerHP -= 5;
            }

            ShowStats();
            Console.WriteLine("Нажмите чтобы перейти в следующую комнату");
            Console.ReadKey();

        }

        static void UsePotion()
        {
            if (zelye > 0)
            {
                zelye--;
                playerHP += 30;
                if (playerHP > maxHP) playerHP = maxHP;
                Console.WriteLine($"Вы использовали зелье. HP {playerHP}");
            }
            else
            {
                Console.WriteLine("Нет зелий!");
            }
        }

        static void ShowStats()
        {
            Console.WriteLine($"HP: {playerHP}/{maxHP} | Золото: {gold} | Зелья: {zelye} | Стрелы: {arrows}");
        }

        static void FightBoss()
        {
            int bossHP = 100;
            int turn = 0;

            Console.WriteLine("ФИНАЛЬНЫЙ БОСС!");

            while (bossHP > 0 && playerHP > 0)
            {
                turn++;

                Console.WriteLine("1 - Меч  2 - Лук  3 - Зелье");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    int damage = random.Next(MINdamage, MAXddamage + 1);
                    bossHP -= damage;
                    Console.WriteLine($"Урон: {damage}");
                }
                else if (choice == "2" && arrows > 0)
                {
                    int damage = random.Next(5, 16);
                    arrows--;
                    bossHP -= damage;
                    Console.WriteLine($"Выстрел: {damage}");
                }
                else if (choice == "3")
                {
                    UsePotion();
                    continue;
                }

                if (bossHP > 0)
                {
                    int attack = random.Next(15, 26);

                    if (random.Next(0, 4) == 0)
                    {
                        Console.WriteLine("Особая атака!");
                        playerHP -= attack;
                        playerHP -= attack;
                    }
                    else
                    {
                        playerHP -= attack;
                    }

                    if (turn % 3 == 0 && random.Next(0, 2) == 0)
                    {
                        bossHP += 10;
                        Console.WriteLine("Босс восстановил 10 HP!");
                    }
                }

                ShowStats();
            }
            EndGame(playerHP > 0);
        }

        static void EndGame(bool isWin)
        {
            if (isWin)
                Console.WriteLine("ПОБЕДА! Вы прошли подземелье!");
            else
                Console.WriteLine("Вы погибли... GAME OVER :(");
            Console.WriteLine();
            Console.WriteLine("Спасибо за игру!");
        }
    }
}

