using GymManagementSystem.BLL.ViewModels.Members;
using GymManagementSystem.BLL.ViewModels.MemberShips;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface IMembershipService
    {
        IEnumerable<MemberShipViewModel> GetAllMemberShips();
        bool CreateMembership(CreateMemberShipViewModel CreatedMemberShip);
        bool DeleteMemberShip(int MemberId);
        IEnumerable<PlanSelectListViewModel> GetPlansForDropDown();
        IEnumerable<MemberSelectListViewModel> GetMembersForDropDown();
    }
}
