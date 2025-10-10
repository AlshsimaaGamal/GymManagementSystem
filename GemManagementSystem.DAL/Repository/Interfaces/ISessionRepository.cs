using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.DAL.Repository.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        IEnumerable<Session> GetAllWithDetails();
        int GetCountOfBookSlots(int sessionId);
    }
}
