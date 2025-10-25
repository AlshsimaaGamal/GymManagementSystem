using AutoMapper;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Members;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.BLL.Services.Implementations
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;

        public MemberService(IUnitOfWork unitOfWork, IMapper mapper, IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }

        public bool CreateMember(CreateMemberViewModel memberViewModel)
        {
            try
            {
                if (IsEmailExist(memberViewModel.Email) || IsPhoneExist(memberViewModel.Phone))
                    return false;


                var photoPath = _attachmentService.Upload(memberViewModel.PhotoFile, "Members");
                if (string.IsNullOrEmpty(photoPath))
                    return false;

                var member = _mapper.Map<CreateMemberViewModel, Member>(memberViewModel);
                member.PhotoUrl = photoPath;
                _unitOfWork.Repository<Member>().Add(member);
                return _unitOfWork.Save() > 0;
            }
            catch
            {
                return false;
            }
        }
        public bool DeleteMember(int memberId)
        {
            var member = _unitOfWork.Repository<Member>().GetById(memberId);
            if (member == null)
                return false;

            var HasactiveBooking = _unitOfWork.Repository<MemberSession>()
                .GetAll().Any(x => x.MemberId == memberId && x.IsAttended);

            if (HasactiveBooking)
                return false;

            _unitOfWork.Repository<Member>().Delete(member);
            _attachmentService.Delete(member?.PhotoUrl ?? "", "Members");
            return _unitOfWork.Save() > 0;
        }
        public IEnumerable<MemberViewModel> GetAllMember()
        {
            var members = _unitOfWork.Repository<Member>().GetAll();
            if (members == null || !members.Any())
                return Enumerable.Empty<MemberViewModel>();

            var membersVM = _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
            return membersVM;

        }
        public MemberViewModel? GetMemberDetails(int id)
        {
            var member = _unitOfWork.Repository<Member>().GetById(id);
            if (member == null)
                return null;
            var memberVM = _mapper.Map<Member, MemberViewModel>(member);
            var activeMemberShip = _unitOfWork.Repository<MemberShip>().GetAll()
                        .Where(x => x.MemberId == id && x.EndDate >= DateTime.Now)
                        .FirstOrDefault();

            if (activeMemberShip != null)
            {
                memberVM.MemberShipStartDate = activeMemberShip?.StartDate.ToShortDateString();
                memberVM.MemberShipEndDate = activeMemberShip?.EndDate.ToShortDateString();
                var plan = _unitOfWork.Repository<Plan>().GetById(activeMemberShip?.PlanId ?? 0);
                memberVM.PlanName = plan?.Name;
            }

            return memberVM;
        }
        public HealthRecordViewModel? GetMemberHealthRecord(int memberId)
        {
            var healthRecord = _unitOfWork.Repository<HealthRecord>().GetById(memberId);
            if (healthRecord == null)
                return null;

            var healthRecordVM = _mapper.Map<HealthRecord, HealthRecordViewModel>(healthRecord);
            return healthRecordVM;
        }
        public UpdateMemberViewModel? GetMemberToUpdate(int memberId)
        {
            var member = _unitOfWork.Repository<Member>().GetById(memberId);
            if (member == null)
                return null;

            var updateModel = _mapper.Map<UpdateMemberViewModel>(member);
            return updateModel;
        }
        public bool UpdateMember(int memberId, UpdateMemberViewModel memberViewModel)
        {
            var member = _unitOfWork.Repository<Member>().GetById(memberId);
            if (member == null)
                return false;

            var emailExist = _unitOfWork.Repository<Member>().GetAll()
                .Where(x => x.Email == memberViewModel.Email && x.Id != memberId);

            var phoneExist = _unitOfWork.Repository<Member>().GetAll()
                .Where(x => x.Phone == memberViewModel.Phone && x.Id != memberId);

            if (emailExist.Any() || phoneExist.Any())
                return false;

            member.Email = memberViewModel.Email;
            member.Phone = memberViewModel.Phone;
            member.Address.BuildingNumber = memberViewModel.BuildingNumber;
            member.Address.Street = memberViewModel.Streat;
            member.Address.City = memberViewModel.City;
            _unitOfWork.Repository<Member>().Update(member);
            return _unitOfWork.Save() > 0;
        }
        private bool IsEmailExist(string email)
            => _unitOfWork.Repository<Member>().GetAll().Any(x => x.Email == email);
        private bool IsPhoneExist(string phone)
            => _unitOfWork.Repository<Member>().GetAll().Any(x => x.Phone == phone);
    }
}
