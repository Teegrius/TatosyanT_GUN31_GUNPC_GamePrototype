using System;
using GamePrototype.Units;
using GamePrototype.Items.EquipItems;
using GamePrototype.Items.EconomicItems;
using GamePrototype.Dungeon;
using GamePrototype.Utils;

namespace GamePrototype
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome, player!");

            // Ask for player name
            Console.WriteLine("Enter your name:");
            string playerName = Console.ReadLine() ?? "Hero";
            var player = new Player(playerName, 30, 6);

            Console.WriteLine($"Hello {player.Name}");
            Console.WriteLine("Entering the Dungeon...");

            // Create rooms
            var room1 = new DungeonRoom("Empty Room", 1);
            var room2 = new DungeonRoom("Goblin Room", 2);
            var room3 = new DungeonRoom("Treasure Room", 3);

            // Set directions (0 = forward, -1 = left, 1 = right)
            room1.TrySetDirection(0, room2);
            room2.TrySetDirection(0, room3);

            // Add enemies
            var goblin = new Goblin("Goblin", 18, 2);
            room2.AddEnemy(goblin);

            // Add loot
            var gold = new Gold("Gold", 10);
            var grindstone = new Grindstone("Grindstone", 4);
            room3.AddLoot(gold);
            room3.AddLoot(grindstone);

            // Enter rooms sequentially
            room1.EnterRoom();
            room2.EnterRoom();
            room3.EnterRoom();

            // Test armour durability
            var armor = new Armour("Basic Armor", 10, 3);
            player.Inventory.Equip(EquipSlot.Armour, armor);

            Console.WriteLine("\nTesting armor durability:");
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"\nHit {i}:");
                player.ReceiveDamage(5);
                if (player.IsDead)
                {
                    Console.WriteLine("Player died.");
                    break;
                }
            }

            Console.WriteLine("\nDemo finished. Press any key to exit...");
            Console.ReadKey();
        }
    }
}
