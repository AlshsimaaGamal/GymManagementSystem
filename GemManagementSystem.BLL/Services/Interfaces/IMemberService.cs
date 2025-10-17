using GymManagementSystem.BLL.ViewModels.Members;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface IMemberService
    {
        IEnumerable<MemberViewModel> GetAllMember();
        MemberViewModel? GetMemberDetails(int memberId);
        UpdateMemberViewModel? GetMemberToUpdate(int memberId);
        HealthRecordViewModel? GetMemberHealthRecord(int memberId);
        bool CreateMember(CreateMemberViewModel memberViewModel);
        bool DeleteMember(int memberId);
        bool UpdateMember(int memberId, UpdateMemberViewModel memberViewModel);
    }
}
