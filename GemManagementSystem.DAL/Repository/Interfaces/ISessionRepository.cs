using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.DAL.Repository.Interfaces
{
    public interface ISessionRepository
    {
        Session? GetById(int id);
        IEnumerable<Session> GetAll();
        int Add(Session session);
        int Update(Session session);
        bool Delete(int id);
    }
}
