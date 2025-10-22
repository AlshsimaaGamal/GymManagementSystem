using AutoMapper;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Plans;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.BLL.Services.Implementations
{
    public class PLanService : IPLanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public PLanService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var plans = _unitOfWork.Repository<Plan>().GetAll();
            if (plans == null || !plans.Any())
                return Enumerable.Empty<PlanViewModel>();
            var plansVM = _mapper.Map<IEnumerable<Plan>, IEnumerable<PlanViewModel>>(plans);
            return plansVM;
        }
        public PlanViewModel? GetPlanDetails(int planId)
        {
            var plan = _unitOfWork.Repository<Plan>().GetById(planId);
            if (plan == null)
                return null;

            var planViewModel = _mapper.Map<Plan, PlanViewModel>(plan);
            return planViewModel;
        }
        public UpdatePlanViewModel? GetPlanToUpdate(int planId)
        {
            var plan = _unitOfWork.Repository<Plan>().GetById(planId);
            if (plan == null)
                return null;

            var planViewModel = _mapper.Map<Plan, UpdatePlanViewModel>(plan);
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
            plan.DurationDays = planViewModel.DurationDays;
            plan.Price = planViewModel.Price;
            _unitOfWork.Repository<Plan>().Update(plan);
            return _unitOfWork.Save() > 0;
        }
    }
}
