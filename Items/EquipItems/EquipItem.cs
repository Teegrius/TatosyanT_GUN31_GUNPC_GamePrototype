using System;
using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    public abstract class EquipItem
    {
        public string Name { get; private set; }
        public uint MaxDurability { get; protected set; }
        public uint Durability { get; protected set; }

        public abstract EquipSlot Slot { get; }

        protected EquipItem(string name, uint maxDurability = 10)
        {
            Name = name;
            MaxDurability = maxDurability;
            Durability = maxDurability;
        }

        public void ReduceDurability(uint amount = 1)
        {
            if (amount == 0) return;
            Durability = Math.Max(0, Durability - amount);
        }

        public void Repair(uint amount)
        {
            Durability = Math.Min(MaxDurability, Durability + amount);
        }

        public bool IsBroken => Durability == 0;
    }
}
