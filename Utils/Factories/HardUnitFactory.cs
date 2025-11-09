using GamePrototype.Units;

namespace GamePrototype.Utils
{
    public class HardUnitFactory : IUnitFactory
    {
        public Player CreatePlayer(string name)
        {
            return new Player(name, 25, 7); // Меньше здоровья, больше урон — сложнее
        }

        public Unit CreateEnemy()
        {
            return new Goblin("Strong Goblin", 25, 5);
        }
    }
}