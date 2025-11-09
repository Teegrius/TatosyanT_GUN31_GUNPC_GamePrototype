using GamePrototype.Dungeon;
using GamePrototype.Game;
using GamePrototype.Units;
using GamePrototype.Utils;
using GamePrototype.Utils;
using GamePrototype.Dungeon;
using System;

namespace GamePrototype
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Welcome to Dungeon Adventure ===");
            Console.WriteLine("Enter your name:");
            string playerName = Console.ReadLine() ?? "Hero";

            var player = new Player(playerName, 30, 6);
            Console.WriteLine($"\nHello, {player.Name}! Prepare for battle...");

            // 🔹 Step 1: Choose difficulty
            Console.WriteLine("\nChoose difficulty level:");
            Console.WriteLine("1 - Easy");
            Console.WriteLine("2 - Hard");

            Difficulty difficulty;
            while (true)
            {
                Console.Write("Enter 1 or 2: ");
                string? input = Console.ReadLine();
                if (input == "1")
                {
                    difficulty = Difficulty.Easy;
                    break;
                }
                else if (input == "2")
                {
                    difficulty = Difficulty.Hard;
                    break;
                }
                Console.WriteLine("Invalid choice, try again.");
            }

            // 🔹 Step 2: Initialize factory & builder based on difficulty
            IUnitFactory unitFactory;
            DungeonBuilderBase dungeonBuilder;

            if (difficulty == Difficulty.Easy)
            {
                unitFactory = new EasyUnitFactory();
                dungeonBuilder = new EasyDungeonBuilder();
            }
            else
            {
                unitFactory = new HardUnitFactory();
                dungeonBuilder = new HardDungeonBuilder();
            }

            // 🔹 Step 3: Build dungeon
            var startingRoom = dungeonBuilder.BuildDungeon();

            Console.WriteLine($"\nDifficulty set to {difficulty}");
            Console.WriteLine("Dungeon created. Let’s begin!\n");

            // 🔹 Step 4: Start main game loop
            var gameLoop = new GameLoop(player, startingRoom, unitFactory);
            gameLoop.Start();

            Console.WriteLine("\n=== Game Over ===");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
