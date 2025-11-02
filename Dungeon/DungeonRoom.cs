using System;
using System.Collections.Generic;
using GamePrototype.Units;
using GamePrototype.Items.EconomicItems;
using GamePrototype.Dungeon;

namespace GamePrototype.Dungeon
{
    public class DungeonRoom
    {
        public string Name { get; private set; }
        public int RoomId { get; private set; }
        public Dictionary<Direction, DungeonRoom> Connections { get; private set; }
        public List<Unit> Enemies { get; private set; }
        public List<EconomicItem> Loot { get; private set; }

        public DungeonRoom(string name, int roomId)
        {
            Name = name;
            RoomId = roomId;
            Connections = new Dictionary<Direction, DungeonRoom>();
            Enemies = new List<Unit>();
            Loot = new List<EconomicItem>();
        }

        public void TrySetDirection(Direction dir, DungeonRoom room)
        {
            Connections[dir] = room;
        }

        public void AddEnemy(Unit enemy)
        {
            Enemies.Add(enemy);
        }

        public void AddLoot(EconomicItem item)
        {
            Loot.Add(item);
        }

        public void EnterRoom()
        {
            Console.WriteLine($"\nEntered room: {Name}");
            if (Enemies.Count > 0)
            {
                Console.WriteLine($"Enemies present: {Enemies.Count}");
            }
            if (Loot.Count > 0)
            {
                Console.WriteLine($"Loot available: {Loot.Count}");
            }
        }
    }
}
