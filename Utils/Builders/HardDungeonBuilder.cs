namespace GamePrototype.Dungeon
{
    public class HardDungeonBuilder : DungeonBuilderBase
    {
        public override DungeonRoom BuildDungeon()
        {
            var room1 = new DungeonRoom("Dark Entrance", 1);
            var room2 = new DungeonRoom("Strong Goblin Room", 2);
            var room3 = new DungeonRoom("Dangerous Treasure Room", 3);

            room1.TrySetDirection(0, room2);
            room2.TrySetDirection(0, room3);

            var goblin = new GamePrototype.Units.Goblin("Strong Goblin", 30, 6);
            room2.AddEnemy(goblin);

            var gold = new GamePrototype.Items.EconomicItems.Gold("Gold", 20);
            room3.AddLoot(gold);

            return room1;
        }
    }
}