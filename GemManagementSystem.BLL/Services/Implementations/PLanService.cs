using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Plans;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.BLL.Services.Implementations
{
    public class PLanService : IPLanService
    {
        private readonly IUnitOfWork _unitOfWork;
        public PLanService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var plans = _unitOfWork.Repository<Plan>().GetAll();
            if (plans == null || !plans.Any())
                return Enumerable.Empty<PlanViewModel>();
            var planViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDay = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            }).ToList();
            return planViewModels;
        }
        public PlanViewModel? GetPlanDetails(int planId)
        {
            var plan = _unitOfWork.Repository<Plan>().GetById(planId);
            if (plan == null)
                return null;

            var planViewModel = new PlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                DurationDay = plan.DurationDays,
                Price = plan.Price,
                IsActive = plan.IsActive
            };
            return planViewModel;
        }
        public bool TogglePlan(int planId)
        {
            var plan = _unitOfWork.Repository<Plan>().GetById(planId);
            if (plan == null)
                return false;
            var HasActiveMemberships = _unitOfWork.Repository<MemberShip>()
                .GetAll().Any(x => x.PlanId == planId && x.EndDate >= DateTime.Now);
            if (HasActiveMemberships)
                return false;

            plan.IsActive = !plan.IsActive;
            _unitOfWork.Repository<Plan>().Update(plan);
            return _unitOfWork.Save() > 0;
        }
        public bool UpdatePlan(int planId, UpdatePlanViewModel planViewModel)
        {
            var plan = _unitOfWork.Repository<Plan>().GetById(planId);
            if (plan == null)
                return false;
            var HasActiveMemberships = _unitOfWork.Repository<MemberShip>()
                .GetAll().Any(x => x.PlanId == planId && x.EndDate >= DateTime.Now);
            if (HasActiveMemberships)
                return false;

            plan.Name = planViewModel.Name;
            plan.Description = planViewModel.Description;
            plan.DurationDays = planViewModel.DurationDay;
            plan.Price = planViewModel.Price;
            _unitOfWork.Repository<Plan>().Update(plan);
            return _unitOfWork.Save() > 0;
        }
    }
}
