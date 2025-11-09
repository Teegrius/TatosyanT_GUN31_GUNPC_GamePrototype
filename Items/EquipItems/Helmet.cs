using System;
using GamePrototype.Units;

namespace GamePrototype.Items.EquipItems
{
    public class Helmet : Armour
    {
        public Helmet(string name, int defense, int durability)
            : base(name, defense, durability)
        {
        }

        // Not overriding because base Armour doesn't declare virtual TakeDamage.
        // This is a helmet-specific handler — Game code should call item.TakeDamage if needed.
        public void TakeDamage(int damage)
        {
            // Decrease durability depending on damage (simple -1 per hit)
            if (Durability > 0)
            {
                Durability--;
                Console.WriteLine($"{Name} lost 1 point of durability (now {Durability}/{MaxDurability}).");
                if (Durability == 0)
                    Console.WriteLine($"{Name} is broken!");
            }
        }
    }
}