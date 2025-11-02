using System;
using System.Collections.Generic;
using GamePrototype.Items.EquipItems;
using GamePrototype.Utils;

namespace GamePrototype.Units
{
    public class Inventory
    {
        public Dictionary<EquipSlot, EquipItem> Equipment { get; private set; }

        public Inventory()
        {
            Equipment = new Dictionary<EquipSlot, EquipItem>();
        }

        public void Equip(EquipSlot slot, EquipItem item)
        {
            if (Equipment.ContainsKey(slot))
            {
                Console.WriteLine($"Replacing {Equipment[slot].Name} with {item.Name} in slot {slot}");
            }
            Equipment[slot] = item;
            Console.WriteLine($"Equipped {item} to slot {slot}");
        }

        public Armour? GetEquippedArmor()
        {
            if (Equipment.TryGetValue(EquipSlot.Armour, out var item) && item is Armour armour)
                return armour;
            return null;
        }

        public Weapon? GetEquippedWeapon()
        {
            if (Equipment.TryGetValue(EquipSlot.Weapon, out var item) && item is Weapon weapon)
                return weapon;
            return null;
        }
    }
}
