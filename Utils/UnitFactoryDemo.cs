using GamePrototype.Units;

namespace GamePrototype.Utils
{
    public static class UnitFactoryDemo
    {
        public static Player CreatePlayer()
        {
            return new Player("Hero", 30f, 6); // name, maxHealth, baseDamage
        }

        public static Goblin CreateGoblin()
        {
            return new Goblin("Goblin", 18f, 2); // name, maxHealth, baseDamage
        }
    }
}
