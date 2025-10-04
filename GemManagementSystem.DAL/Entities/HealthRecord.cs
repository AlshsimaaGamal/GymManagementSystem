namespace GymManagementSystem.DAL.Entities
{
    public class HealthRecord : BaseEntity
    {
        public decimal Weight { get; set; }
        public decimal Height { get; set; }
        public string BloodType { get; set; } = null!;
        public string Note { get; set; } = null!;

        // last updated based on updated at in base entity
        public Member Member { get; set; } = null!;
    }
}
