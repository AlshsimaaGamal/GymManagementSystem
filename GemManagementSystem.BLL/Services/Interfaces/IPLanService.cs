using GymManagementSystem.BLL.ViewModels.Plans;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface IPLanService
    {
        IEnumerable<PlanViewModel> GetAllPlans();
        PlanViewModel? GetPlanDetails(int planId);
        UpdatePlanViewModel? GetPlanToUpdate(int planId);
        bool TogglePlan(int planId);
        bool UpdatePlan(int planId, UpdatePlanViewModel planViewModel);
    }
}
