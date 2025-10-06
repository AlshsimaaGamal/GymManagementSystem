using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Members;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.BLL.Services.Implementations
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MemberService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public bool CreateMember(CreateMemberViewModel memberViewModel)
        {
            if (IsEmailExist(memberViewModel.Email) || IsPhoneExist(memberViewModel.Phone))
                return false;

            var member = new Member
            {
                Email = memberViewModel.Email,
                Phone = memberViewModel.Phone,
                DateOfBirth = memberViewModel.DateOfBirth,
                Gender = memberViewModel.Gender,
                Name = memberViewModel.Name,
                CreatedAt = DateTime.Now,
                HealthRecord = new HealthRecord
                {
                    Weight = memberViewModel.Weight,
                    Height = memberViewModel.Height,
                    BloodType = memberViewModel.BloodType,
                    Note = memberViewModel.Note,
                },
                Address = new Address
                {
                    BuildingNumber = memberViewModel.BuildingNumber,
                    Street = memberViewModel.Streat,
                    City = memberViewModel.City
                }
            };
            _unitOfWork.Repository<Member>().Add(member);
            return _unitOfWork.Save() > 0;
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
            return _unitOfWork.Save() > 0;
        }
        public IEnumerable<MemberViewModel> GetAllMember()
        {
            var members = _unitOfWork.Repository<Member>().GetAll();
            if (members == null || !members.Any())
                return Enumerable.Empty<MemberViewModel>();

            var membersVM = members.Select(x => new MemberViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                Photo = x.PhotoUrl,
                Gender = x.Gender.ToString(),
            });
            return membersVM;
        }
        public MemberViewModel? GetMemberDetails(int id)
        {
            var member = _unitOfWork.Repository<Member>().GetById(id);
            if (member == null)
                return null;

            var memberVM = new MemberViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Photo = member.PhotoUrl,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"
            };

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

            var healthRecordVM = new HealthRecordViewModel
            {
                Id = healthRecord.Id,
                Weight = healthRecord.Weight,
                Height = healthRecord.Height,
                BloodType = healthRecord.BloodType,
                Note = healthRecord.Note
            };
            return healthRecordVM;
        }
        public bool UpdateMember(int memberId, UpdateMemberViewModel memberViewModel)
        {
            var member = _unitOfWork.Repository<Member>().GetById(memberId);
            if (member == null)
                return false;

            if (member.Email != memberViewModel.Email && IsEmailExist(memberViewModel.Email))
                return false;

            if (member.Phone != memberViewModel.Phone && IsPhoneExist(memberViewModel.Phone))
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
