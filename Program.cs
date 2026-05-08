using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Threading;

namespace DZ_4_2cem
{
    internal class Program
    {
        public const string path_buttle_log = "battle.log";
        public const string path_GameSaveFile = "GameSaveFile.txt";
        static int time = 0;
        private static CancellationTokenSource cts = new CancellationTokenSource();

        static void BattleStatistics(string path)
        {
            if (!File.Exists(path_buttle_log))
            {
                Console.WriteLine("Файл не найден");
                return;
            }

            int attack_count = 0;
            int heal_count = 0;
            int event_count = 0;
            int cast_cancelled_count = 0;
            int cast_success_count = 0;

            string[] lines = File.ReadAllLines(path_buttle_log);
            foreach (string line in lines)
            {
                if (line.StartsWith("ATTACK"))
                    attack_count++;
                else if (line.StartsWith("HEAL"))
                    heal_count++;
                else if (line.StartsWith("EVENT"))
                    event_count++;
                else if (line.StartsWith("CAST_CANCELLED"))
                    cast_cancelled_count++;
                else if (line.StartsWith("CAST_SUCCESS"))
                    cast_success_count++;
            }

            Console.WriteLine("Статистика боя:");
            Console.WriteLine($"Атак: {attack_count}");
            Console.WriteLine($"Лечений: {heal_count}");
            Console.WriteLine($"Событий: {event_count}");
            Console.WriteLine($"Удачных заклинаний: {cast_success_count}");
            Console.WriteLine($"Прерванных заклинаний: {cast_cancelled_count}");
        }

        public static async Task RunGameClockAsync(CancellationToken token)
        {
            try
            {
                while (true)
                {
                    token.ThrowIfCancellationRequested();

                    int left = Console.CursorLeft;
                    int top = Console.CursorTop;
                    Console.SetCursorPosition(0, 0);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"tick = {++time}");
                    Console.ResetColor();
                    Console.SetCursorPosition(left, top);

                    await Task.Delay(1000, token);
                }
            }
            catch (OperationCanceledException) { }
        }

        public static async Task RunEventsAsync(CancellationToken token, Player player)
        {
            Random rand = new Random();

            try
            {
                while (true)
                {
                    token.ThrowIfCancellationRequested();

                    int delay = rand.Next(2, 6);
                    await Task.Delay(delay * 1000, token);

                    int eventType = rand.Next(0, 3);
                    string logLine = "";

                    if (eventType == 0)
                    {
                        int dmg = rand.Next(2, 7);
                        int newHP = player.PlayerHP - dmg;
                        if (newHP < 0) newHP = 0;
                        player.ReduceHP(dmg);
                        logLine = $"{DateTime.Now:HH:mm:ss} | EVENT | kind=RAGE | hpDelta=-{dmg} | playerHP={player.PlayerHP}";
                        Console.WriteLine($"Ярость врага! Вы потеряли {dmg} HP!");
                    }
                    else if (eventType == 1) 
                    {
                        int heal = rand.Next(1, 5);
                        player.IncreaseHP(heal);
                        logLine = $"{DateTime.Now:HH:mm:ss} | EVENT | kind=BANDAGE | hpDelta=+{heal} | playerHP={player.PlayerHP}";
                        Console.WriteLine($"Найден бинт! +{heal} HP!");
                    }
                    else 
                    {
                        logLine = $"{DateTime.Now:HH:mm:ss} | EVENT | kind=CALM | hpDelta=0 | playerHP={player.PlayerHP}";
                        Console.WriteLine("Тишина...");
                    }

                    File.AppendAllText(path_buttle_log, logLine + Environment.NewLine);
                }
            }
            catch (OperationCanceledException) { }
        }

        static async Task Main(string[] args)
        {
            string result;
            Player player = null;

            Task clockTask = RunGameClockAsync(cts.Token);
            Task eventsTask = null;

            Console.WriteLine($"\n\n");
            while (true)
            {
                if (!File.Exists(path_buttle_log) || !File.Exists(path_GameSaveFile))
                {
                    File.WriteAllText(path_buttle_log, "");
                    File.WriteAllText(path_GameSaveFile, "");
                    Console.WriteLine("Введите имя игрока");
                    string name = Console.ReadLine();
                    player = new Player(name);
                    break;
                }
                else
                {
                    Console.WriteLine("Меню:");
                    Console.WriteLine("1 - Начать заново \n2 - Продолжить");
                    result = Console.ReadLine();

                    if (result == "1")
                    {
                        File.Delete(path_buttle_log);
                        File.Delete(path_GameSaveFile);
                        Console.WriteLine("Вся информация удалена, можно начинать новую игру");
                        Console.WriteLine("Введите имя игрока");
                        string name = Console.ReadLine();
                        player = new Player(name);
                        break;
                    }
                    else if (result == "2")
                    {
                        BattleStatistics(path_buttle_log);
                        Console.WriteLine("Введите имя игрока");
                        string name = Console.ReadLine();
                        player = new Player(name);
                        break;
                    }
                }
            }
            eventsTask = RunEventsAsync(cts.Token, player);

            while (true)
            {
                Console.WriteLine("\nКоманды: attack, heal, stats, log, cast, exit");
                string command = Console.ReadLine()?.ToLower();

                if (command == "exit")
                {
                    cts.Cancel();
                    await clockTask;
                    if (eventsTask != null) await eventsTask;
                    Console.WriteLine("Игра завершена");
                    break;
                }
                else if (command == "attack")
                {
                    player.Attack();
                }
                else if (command == "heal")
                {
                    player.Heal();
                }
                else if (command == "stats")
                {
                    player.Stats(time);
                }
                else if (command == "log")
                {
                    player.Log();
                }
                else if (command == "cast")
                {
                    await player.CastAsync(cts.Token);
                }
                if (player.EnemyHP <= 0)
                {
                    Console.WriteLine($"Бой закончен. Победил: {player.name}");
                    BattleStatistics(path_buttle_log);
                    File.Delete(path_buttle_log);
                    File.Delete(path_GameSaveFile);
                    cts.Cancel();
                    await clockTask;
                    if (eventsTask != null) await eventsTask;
                    break;
                }
                else if (player.PlayerHP <= 0)
                {
                    Console.WriteLine("Бой закончен. Победил: Противник");
                    BattleStatistics(path_buttle_log);
                    File.Delete(path_buttle_log);
                    File.Delete(path_GameSaveFile);
                    cts.Cancel();
                    await clockTask;
                    if (eventsTask != null) await eventsTask;
                    break;
                }
            }
        }
    }
}