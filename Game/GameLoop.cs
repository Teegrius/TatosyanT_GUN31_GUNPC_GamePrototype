using System;
using GamePrototype.Units;
using GamePrototype.Dungeon;
using GamePrototype.Items.EconomicItems;
using GamePrototype.Utils;

namespace GamePrototype.Game
{
    public class GameLoop
    {
        private Player _player;
        private DungeonRoom _currentRoom;
        private IUnitFactory _unitFactory;

        public GameLoop(Player player, DungeonRoom startingRoom, IUnitFactory unitFactory)
        {
            _player = player;
            _currentRoom = startingRoom;
            _unitFactory = unitFactory;
        }

        public void Start()
        {
            Console.WriteLine("Game started!");
            EnterRoom(_currentRoom);
        }

        private void EnterRoom(DungeonRoom room)
        {
            _currentRoom = room;
            room.EnterRoom();

            if (room.Enemies.Count > 0)
            {
                foreach (var enemy in room.Enemies)
                {
                    Console.WriteLine($"\nBattle with {enemy.Name} starts!");
                    Battle(enemy);
                    if (_player.IsDead)
                    {
                        Console.WriteLine("You died! Game over.");
                        return;
                    }
                    Console.WriteLine($"{enemy.Name} defeated!");
                }
            }

            if (room.Loot.Count > 0)
            {
                foreach (var item in room.Loot)
                {
                    Console.WriteLine($"Picked up {item}");
                    // TODO: add inventory logic
                }
            }

            ChooseDirection(room);
        }

        private void Battle(Unit enemy)
        {
            while (!_player.IsDead && !enemy.IsDead)
            {
                Console.WriteLine("\nChoose: 1-Rock, 2-Paper, 3-Scissors");
                string? input = Console.ReadLine();
                if (!int.TryParse(input, out int choice) || choice < 1 || choice > 3)
                {
                    Console.WriteLine("Invalid choice. Try again.");
                    continue;
                }

                int enemyChoice = new Random().Next(1, 4);
                int result = (choice - enemyChoice + 3) % 3;

                switch (result)
                {
                    case 0:
                        Console.WriteLine("Draw!");
                        break;
                    case 1:
                        int damageToEnemy = _player.BaseDamage;
                        var weapon = _player.Inventory.GetEquippedWeapon();
                        if (weapon != null) damageToEnemy += weapon.Damage;
                        enemy.ReceiveDamage(damageToEnemy);
                        weapon?.ReduceDurability(1);
                        break;
                    case 2:
                        int damageToPlayer = enemy.BaseDamage;
                        var enemyWeapon = enemy.Inventory.GetEquippedWeapon();
                        if (enemyWeapon != null) damageToPlayer += enemyWeapon.Damage;
                        _player.ReceiveDamage(damageToPlayer);
                        break;
                }
            }
        }

        private void ChooseDirection(DungeonRoom room)
        {
            if (room.Connections.Count == 0)
            {
                Console.WriteLine("No exits from this room. Game ends here.");
                return;
            }

            Console.WriteLine("\nAvailable directions:");
            foreach (var kvp in room.Connections)
            {
                Console.WriteLine($"{(int)kvp.Key}: {kvp.Value.Name}");
            }

            Direction dir;
            while (true)
            {
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int dirInput) && Enum.IsDefined(typeof(Direction), dirInput))
                {
                    dir = (Direction)dirInput;
                    break;
                }
                Console.WriteLine("Invalid direction. Try again.");
            }

            if (room.Connections.TryGetValue(dir, out var nextRoom))
            {
                EnterRoom(nextRoom);
            }
            else
            {
                Console.WriteLine("No room in that direction. Choose again.");
                ChooseDirection(room);
            }
        }
    }
}
