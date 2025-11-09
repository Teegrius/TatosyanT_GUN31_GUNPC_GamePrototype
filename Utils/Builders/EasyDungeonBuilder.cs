namespace GamePrototype.Dungeon
{
    public class EasyDungeonBuilder : DungeonBuilderBase
    {
        public override DungeonRoom BuildDungeon()
        {
            var room1 = new DungeonRoom("Entrance Hall", 1);
            var room2 = new DungeonRoom("Weak Goblin Room", 2);
            var room3 = new DungeonRoom("Small Treasure Room", 3);

            room1.TrySetDirection(0, room2);
            room2.TrySetDirection(0, room3);

            var goblin = new GamePrototype.Units.Goblin("Weak Goblin", 15, 2);
            room2.AddEnemy(goblin);

            var gold = new GamePrototype.Items.EconomicItems.Gold("Gold", 10);
            room3.AddLoot(gold);

            return room1;
        }
    }
}