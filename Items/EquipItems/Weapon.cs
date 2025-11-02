using System;
using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    public class Weapon : EquipItem
    {
        public int Damage { get; private set; }

        public override EquipSlot Slot => EquipSlot.Weapon;

        public Weapon(string name, int damage = 10, int maxDurability = 15)
            : base(name, (uint)maxDurability)
        {
            Damage = damage;
        }

        public override string ToString()
        {
            return $"{Name} (Damage: {Damage}, Durability: {Durability}/{MaxDurability})";
        }
    }
}
