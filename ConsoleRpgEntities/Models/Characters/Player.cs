using ConsoleRpgEntities.Models.Abilities.PlayerAbilities;
using ConsoleRpgEntities.Models.Attributes;
using ConsoleRpgEntities.Models.Rooms;

namespace ConsoleRpgEntities.Models.Characters
{
    public class Player : ITargetable, IPlayer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Health { get; set; }
        public int Experience { get; set; }

        // ===========================================
        // ROOM LOCATION
        // ===========================================
        // Foreign key to the room the player is currently in.
        // Nullable because a player might not be in any room (e.g., in character creation).

        public int? RoomId { get; set; }
        public virtual Room Room { get; set; }

        // Navigation property for abilities (many-to-many)
        public virtual ICollection<Ability> Abilities { get; set; } = new List<Ability>();

        public void Attack(ITargetable target)
        {
            // Player-specific attack logic
            Console.WriteLine($"{Name} attacks {target.Name} with a sword!");
        }

        public void UseAbility(IAbility ability, ITargetable target)
        {
            if (Abilities.Contains(ability))
            {
                ability.Activate(this, target);
            }
            else
            {
                Console.WriteLine($"{Name} does not have the ability {ability.Name}!");
            }
        }
    }
}
