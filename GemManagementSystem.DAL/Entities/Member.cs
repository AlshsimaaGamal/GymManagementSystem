namespace GymManagementSystem.DAL.Entities
{
    public class Member : GymUser
    {
        // join date => make based on created at
        public string? PhotoUrl { get; set; }

        public HealthRecord HealthRecord { get; set; } = null!;
        public ICollection<MemberSession> MemberSessions { get; set; } = new List<MemberSession>();
        public ICollection<MemberShip> MemberShips { get; set; } = new List<MemberShip>();
    }
}
