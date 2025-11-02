using System;
using GamePrototype.Units;

namespace GamePrototype.Combat
{
    public static class CombatManager
    {
        public static void Fight(Unit attacker, Unit defender)
        {
            Console.WriteLine($"\n{attacker.Name} attacks {defender.Name}!");
            int damage = attacker.BaseDamage;

            var weapon = attacker.Inventory.GetEquippedWeapon();
            if (weapon != null)
            {
                damage += weapon.Damage;
                weapon.ReduceDurability(1);
            }

            defender.ReceiveDamage(damage);
        }
    }
}
