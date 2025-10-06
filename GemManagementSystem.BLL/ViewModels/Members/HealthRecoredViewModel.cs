namespace GymManagementSystem.BLL.ViewModels.Members
{
    public class HealthRecordViewModel
    {
        public int Id { get; set; }
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public string BloodType { get; set; } = null!;
        public string Note { get; set; }
    }
}
