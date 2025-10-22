using GymManagementSystem.BLL.ViewModels.Sessions;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAllSessions();
        SessionViewModel? GetSessionDetails(int sessionId);
        bool CreateSession(CreateSessionViewModel session);
        bool UpdateSession(int sessionId, UpdateSessionViewModel session);
        bool DeleteSession(int sessionId);
        IEnumerable<CategorySelectViewModel> GetCategoriesForDropDown();
        IEnumerable<TrainerSelectViewModel> GetTrainersForDropDown();
    }
}
