using GamePrototype.Units;

namespace GamePrototype.Utils
{
    public class EasyUnitFactory : IUnitFactory
    {
        public Player CreatePlayer(string name)
        {
            return new Player(name, 40, 5); // Больше здоровья, меньше урон — для лёгкого уровня
        }

        public Unit CreateEnemy()
        {
            return new Goblin("Weak Goblin", 15, 2);
        }
    }
}