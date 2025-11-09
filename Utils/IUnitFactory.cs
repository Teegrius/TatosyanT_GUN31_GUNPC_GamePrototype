using GamePrototype.Units;

namespace GamePrototype.Utils
{
    public interface IUnitFactory
    {
        /// <summary>
        /// Creates a player unit with parameters depending on difficulty.
        /// </summary>
        Player CreatePlayer(string name);

        /// <summary>
        /// Creates a random enemy unit (Goblin, Orc, etc.) depending on difficulty.
        /// </summary>
        Unit CreateEnemy();
    }
}