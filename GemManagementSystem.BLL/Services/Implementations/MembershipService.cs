using AutoMapper;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Members;
using GymManagementSystem.BLL.ViewModels.MemberShips;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.BLL.Services.Implementations
{
    public class MembershipService : IMembershipService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MembershipService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public bool CreateMembership(CreateMemberShipViewModel CreatedMemberShip)
        {
            try
            {
                if (!IsMemberExists(CreatedMemberShip.MemberId) || !IsPlanExists(CreatedMemberShip.PlanId)
                    || HasActiveMemberShip(CreatedMemberShip.MemberId)) return false;
                var MemberShipToCreate = _mapper.Map<MemberShip>(CreatedMemberShip);
                var Plan = _unitOfWork.Repository<Plan>().GetById(CreatedMemberShip.PlanId);
                MemberShipToCreate.EndDate = DateTime.Now.AddDays(Plan!.DurationDays);
                _unitOfWork.MembershipRepository.Add(MemberShipToCreate);
                return _unitOfWork.Save() > 0;
            }
            catch
            {
                return false;
            }
        }
        public bool DeleteMemberShip(int memberId)
        {
            var Repo = _unitOfWork.MembershipRepository;
            var ActiveMemberships = Repo.GetAll().Where(X => X.MemberId == memberId & X.EndDate <= DateTime.Now).FirstOrDefault();

            if (ActiveMemberships is null)
                return false;
            Repo.Delete(ActiveMemberships);
            return _unitOfWork.Save() > 0;
        }
        public IEnumerable<MemberShipViewModel> GetAllMemberShips()
        {
            var memberShips = _unitOfWork.MembershipRepository.GetAllMembershipsWithMemberAndPlan(x => x.EndDate <= DateTime.Now);
            if (!memberShips.Any()) return [];
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberShips);
        }
        public IEnumerable<PlanSelectListViewModel> GetPlansForDropDown()
        {
            var Plans = _unitOfWork.Repository<Plan>().GetAll().Where(X => X.IsActive == true);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(Plans);
        }
        public IEnumerable<MemberSelectListViewModel> GetMembersForDropDown()
        {
            var Members = _unitOfWork.Repository<Member>().GetAll();
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(Members);
        }

        #region Helper Methods 

        private bool IsMemberExists(int memberId)
        {
            return _unitOfWork.Repository<Member>().GetAll().Any(X => X.Id == memberId);
        }
        private bool IsPlanExists(int PlanId)
        {
            return _unitOfWork.Repository<Plan>().GetAll().Any(X => X.Id == PlanId);
        }
        private bool HasActiveMemberShip(int memberId)
        {
            return _unitOfWork.MembershipRepository.GetAll().Any(x => x.MemberId == memberId && x.EndDate <= DateTime.Now);
        }


        #endregion
    }
}
