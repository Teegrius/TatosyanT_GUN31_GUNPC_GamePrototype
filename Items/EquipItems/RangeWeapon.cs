using System;
using GamePrototype.Units;

namespace GamePrototype.Items.EquipItems
{
    public class RangeWeapon : Weapon
    {
        public int Range { get; set; }

        public RangeWeapon(string name, int damage, int durability, int range)
            : base(name, damage, durability)
        {
            Range = range;
        }

        // Regular method (base Weapon might not define virtual Attack)
        public void Attack(Unit target)
        {
            if (Durability > 0)
            {
                target.ReceiveDamage(Damage);
                Durability--;
                Console.WriteLine($"{Name} dealt {Damage} damage to {target.Name} from range {Range}. Durability: {Durability}/{MaxDurability}");
            }
            else
            {
                Console.WriteLine($"{Name} is broken and cannot attack!");
            }
        }

        // Repair accepts an int but stores into uint Durability safely
        public void Repair(int amount)
        {
            if (amount <= 0) return;

            uint add = (uint)amount;
            // Avoid overflow and clamp to MaxDurability
            Durability = (Durability + add > MaxDurability) ? MaxDurability : Durability + add;

            Console.WriteLine($"{Name} repaired by {amount}. Durability is now {Durability}/{MaxDurability}.");
        }
    }
}