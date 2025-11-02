using System;
using System.Collections.Generic;
using GamePrototype.Dungeon;
using GamePrototype.Units;
using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Utils;

namespace GamePrototype.Utils
{
    public static class DungeonBuilder
    {
        public static void BuildDemoDungeon()
        {
            // Создаем комнаты с roomId
            var entrance = new DungeonRoom("Entrance", 1);
            var treasureRoom = new DungeonRoom("Treasure", 2);

            // Добавляем врагов (пример)
            // UnitFactoryDemo должен существовать и быть корректным
            var goblin = new Goblin("Goblin", 18f, 2);
            entrance.AddEnemy(goblin);

            // Добавляем предметы
            var gold = new Gold("Gold", 100);
            var grindstone = new Grindstone("Grindstone", 4);
            entrance.AddLoot(gold);
            entrance.AddLoot(grindstone);

            // Пример соединения комнат
            entrance.TrySetDirection(Direction.Forward, treasureRoom);
        }
    }
}
