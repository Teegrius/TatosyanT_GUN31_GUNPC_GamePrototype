using System;
using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    public class Armour : EquipItem
    {
        public int ProtectionPercent { get; private set; }

        public override EquipSlot Slot => EquipSlot.Armour;

        public Armour(string name, int protectionPercent = 5, int maxDurability = 50)
            : base(name, (uint)maxDurability)
        {
            ProtectionPercent = Math.Clamp(protectionPercent, 0, 50);
        }

        public override string ToString()
        {
            return $"{Name} (Prot: {ProtectionPercent}%, Durability: {Durability}/{MaxDurability})";
        }
    }
}
