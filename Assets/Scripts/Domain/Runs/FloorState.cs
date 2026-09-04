using System.Collections.Generic;

namespace Game.Domain.Runs
{
    public sealed class FloorState
    {
        public int FloorNumber { get; }
        public IReadOnlyList<Enemy> Enemies { get; }
        public Boss Boss { get; }

        public bool IsTrialFloor => FloorNumber % 10 == 0;
        public bool IsCleared => Boss != null ? !Boss.IsAlive : Enemies.Count == 0 || IsAllDead();

        public FloorState(int floorNumber, IReadOnlyList<Enemy> enemies, Boss boss = null)
        {
            FloorNumber = floorNumber;
            Enemies = enemies;
            Boss = boss;
        }

        private bool IsAllDead()
        {
            foreach (var enemy in Enemies)
                if (enemy.IsAlive) return false;
            return true;
        }
    }
}
