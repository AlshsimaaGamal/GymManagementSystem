using GymManagementSystem.BLL.ViewModels.Sessions;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAllSessions();
        SessionViewModel? GetSessionDetails(int sessionId);
        bool CreateSession(CreateSessionViewModel session);
        bool UpdateSession(int sessionId, UpdateSessionViewModel session);
        UpdateSessionViewModel? GetSessionToUpdate(int sessionId);
        bool DeleteSession(int sessionId);
        IEnumerable<TrainerSelectViewModel> GetTrainersForDropDown();
        IEnumerable<CategorySelectViewModel> GetCategoriesForDropDown();
    }
}
