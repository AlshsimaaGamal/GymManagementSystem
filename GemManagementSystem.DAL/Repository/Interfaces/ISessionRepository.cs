using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.DAL.Repository.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        IEnumerable<Session> GetAllWithDetails();
        public IEnumerable<Session> GetAllSessionsWithTrainerAndCategory(Func<Session, bool>? condition = null);
        int GetCountOfBookSlots(int sessionId);
    }
}
