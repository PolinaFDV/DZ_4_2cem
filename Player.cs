using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DZ_4_2cem
{
    internal class Player
    {
        public readonly string name;
        private int playerHP;
        private readonly int maxHP = 100;
        private Random random = new Random();

        private int damage;
        private int heal;
        private int cast = 3;

        private int enemyHP = 300;
        public int PlayerHP
        {
            get { return playerHP; }
        }

        public int EnemyHP
        {
            get { return enemyHP; }
        }

        public Player(string name)
        {
            this.name = name;
            playerHP = maxHP;
            damage = random.Next(8, 16);
            heal = random.Next(5, 13);
        }

        public int Attack()
        {
            int currentHP = enemyHP - damage;
            if (currentHP < 0)
            {
                enemyHP = 0;
                File.AppendAllText(Program.path_GameSaveFile, $"ATTACK | dmg={damage} | enemyHP={enemyHP} | playerHP={playerHP}");
                File.AppendAllText(Program.path_buttle_log, $"{DateTime.Now:HH:mm:ss} | ATTACK | dmg={damage} | enemyHP={enemyHP} | playerHP={playerHP}");
                return enemyHP;
            }
            else
            {
                enemyHP -= damage;
                File.AppendAllText(Program.path_GameSaveFile, $"ATTACK | dmg={damage} | enemyHP={enemyHP} | playerHP={playerHP}");
                File.AppendAllText(Program.path_buttle_log, $"{DateTime.Now:HH:mm:ss} | ATTACK | dmg={damage} | enemyHP={enemyHP} | playerHP={playerHP}");
                return enemyHP;
            }
        }

        public int Heal()
        {
            int currentHP = playerHP + heal;
            if (currentHP > maxHP)
            {
                playerHP = maxHP;
                File.AppendAllText(Program.path_GameSaveFile, $"HEAL | value={heal} | playerHP={playerHP} | enemyHP={enemyHP}");
                File.AppendAllText(Program.path_buttle_log, $"{DateTime.Now:HH:mm:ss} | HEAL | value={heal} | playerHP={playerHP} | enemyHP={enemyHP}");
                return playerHP;
            }
            else
            {
                playerHP += heal;
                File.AppendAllText(Program.path_GameSaveFile, $"HEAL | value={heal} | playerHP={playerHP} | enemyHP={enemyHP}");
                File.AppendAllText(Program.path_buttle_log, $"{DateTime.Now:HH:mm:ss} | HEAL | value={heal} | playerHP={playerHP} | enemyHP={enemyHP}");
                return playerHP;
            }
        }

        public void Stats(int tick)
        {
            Console.WriteLine($"Текущие {playerHP}, {enemyHP}, {tick}");
        }

        public void Log()
        {
            string[] lines = File.ReadAllLines(Program.path_buttle_log);
            if (lines.Length == 0)
            {
                Console.WriteLine("Записей пока нет");
            }
            else if (lines.Length <= 10)
            {
                foreach (string line in lines)
                {
                    Console.WriteLine(line);
                }
            }
            else
            {
                for (int i = lines.Length - 10; i < lines.Length; i++)
                {
                    Console.WriteLine(lines[i]);
                }
            }
        }
        public async Task CastAsync(CancellationToken token)
        {
            Console.WriteLine("Заклинание на 3 секунды...");

            File.AppendAllText(Program.path_GameSaveFile, $"CAST_START | durationMs=3000");
            File.AppendAllText(Program.path_buttle_log, $"{DateTime.Now:HH:mm:ss} | CAST_START | durationMs=3000");


            try
            {
                await Task.Delay(3000, token);

                int bonusDmg = random.Next(20, 36);
                enemyHP -= bonusDmg;
                if (enemyHP < 0) enemyHP = 0;

                File.AppendAllText(Program.path_GameSaveFile, $"CAST_SUCCESS | bonusDmg={bonusDmg} | enemyHP={enemyHP} | playerHP={playerHP}");
                File.AppendAllText(Program.path_buttle_log, $"{DateTime.Now:HH:mm:ss} | CAST_SUCCESS | bonusDmg={bonusDmg} | enemyHP={enemyHP} | playerHP={playerHP}");
                Console.WriteLine($"Заклинание успешно! Урон {bonusDmg}!");
            }
            catch (OperationCanceledException)
            {
                File.AppendAllText(Program.path_GameSaveFile, $"CAST_CANCELLED | reason=rage | playerHP={playerHP} | enemyHP={enemyHP}");
                File.AppendAllText(Program.path_buttle_log, $"{DateTime.Now:HH:mm:ss} | CAST_CANCELLED | reason=rage | playerHP={playerHP} | enemyHP={enemyHP}");
                Console.WriteLine("Заклинание прервано!");
            }
        }

        public async Task Exit()
        {
            Console.WriteLine("The end");
            return;
        }
        public void ReduceHP(int amount)
        {
            playerHP -= amount;
            if (playerHP < 0)
            { 
                playerHP = 0; 
            }
        }

        public void IncreaseHP(int amount)
        {
            playerHP += amount;
            if (playerHP > maxHP)
            {
                playerHP = maxHP;
            }
        }
    }

}