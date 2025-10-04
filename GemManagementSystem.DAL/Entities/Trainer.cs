using GymManagementSystem.DAL.Entities.Enums;

namespace GymManagementSystem.DAL.Entities
{
    public class Trainer : GymUser
    {
        public Specialties Specialties { get; set; }
        // hire date based on the create at in the base entity

        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
