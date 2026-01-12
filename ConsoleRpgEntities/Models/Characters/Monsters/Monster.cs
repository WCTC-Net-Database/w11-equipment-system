using ConsoleRpgEntities.Models.Attributes;
using ConsoleRpgEntities.Models.Rooms;

namespace ConsoleRpgEntities.Models.Characters.Monsters
{
    public abstract class Monster : IMonster, ITargetable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Health { get; set; }
        public int AggressionLevel { get; set; }
        public string MonsterType { get; set; }

        // ===========================================
        // ROOM LOCATION
        // ===========================================
        // Foreign key to the room the monster is currently in.

        public int? RoomId { get; set; }
        public virtual Room Room { get; set; }

        protected Monster()
        {
        }

        public abstract void Attack(ITargetable target);
    }
}
