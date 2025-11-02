using System;
using GamePrototype.Items.EquipItems;

namespace GamePrototype.Units
{
    public class Unit
    {
        public string Name { get; private set; }
        public float Health { get; private set; }
        public float MaxHealth { get; private set; }
        public int BaseDamage { get; private set; }
        public Inventory Inventory { get; private set; }

        public Unit(string name, float maxHealth, int baseDamage)
        {
            Name = name;
            MaxHealth = maxHealth;
            Health = MaxHealth;
            BaseDamage = baseDamage;
            Inventory = new Inventory();
        }

        public bool IsDead => Health <= 0;

        public void ReceiveDamage(float incomingDamage)
        {
            float finalDamage = incomingDamage;
            var armour = Inventory.GetEquippedArmor();

            if (armour != null && !armour.IsBroken)
            {
                finalDamage *= 1 - armour.ProtectionPercent / 100f;
                armour.ReduceDurability(1);

                if (armour.IsBroken)
                    Console.WriteLine($"{Name}'s {armour.Name} is broken!");
            }

            Health -= finalDamage;
            if (Health < 0) Health = 0;

            Console.WriteLine($"{Name} received {finalDamage:0.##} damage. HP: {Health}/{MaxHealth}");
        }

        public void Heal(float amount)
        {
            Health = Math.Min(MaxHealth, Health + amount);
            Console.WriteLine($"{Name} healed to {Health}/{MaxHealth}");
        }
    }
}
