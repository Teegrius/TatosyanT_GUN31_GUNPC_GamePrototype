using GamePrototype.Items.EquipItems;

namespace GamePrototype.Units
{
    public class Player : Unit
    {
        public Player(string name, float maxHealth, int baseDamage)
            : base(name, maxHealth, baseDamage)
        {
        }
    }
}
