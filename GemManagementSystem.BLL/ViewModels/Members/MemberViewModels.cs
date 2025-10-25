namespace GymManagementSystem.BLL.ViewModels.Members
{
    public class MemberViewModel
    {
        public int Id { get; set; }
        public string? PhotoUrl { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? DateOfBirth { get; set; }
        public string? MemberShipStartDate { get; set; }
        public string? MemberShipEndDate { get; set; }
        public string? Address { get; set; }
        public string? PlanName { get; set; }
    }
}
