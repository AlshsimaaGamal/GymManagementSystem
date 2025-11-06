using GymManagementSystem.BLL.ViewModels.Booking;
using GymManagementSystem.BLL.ViewModels.Members;
using GymManagementSystem.BLL.ViewModels.Sessions;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface IBookingService
    {
        IEnumerable<SessionViewModel> GetAllSessions();
        IEnumerable<MemberForSessionViewModel> GetMembersForUpcomingBySessionId(int sessionId);
        IEnumerable<MemberForSessionViewModel> GetMembersForOngoingBySessionId(int sessionId);
        IEnumerable<MemberSelectListViewModel> GetMembersForDropDown(int sessionId);
        bool CancelBooking(int memberId, int sessionId);
        bool CreateNewBooking(CreateBookingViewModel model);
        bool MemberAttended(int memberId, int sessionId);
    }
}
