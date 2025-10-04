using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.DAL.Repository.Implementations
{
    public class SessionRepository : ISessionRepository
    {
        private readonly AppDbContext _context;
        public SessionRepository(AppDbContext context)
        {
            _context = context;
        }
        public int Add(Session session)
        {
            _context.Sessions.Add(session);
            _context.SaveChanges();
            return session.Id;
        }

        public bool Delete(int id)
        {
            var session = _context.Sessions.Find(id);
            if (session == null)
                return false;

            _context.Sessions.Remove(session);
            return _context.SaveChanges() > 0;
        }

        public IEnumerable<Session> GetAll() => _context.Sessions.ToList();

        public Session? GetById(int id) => _context.Sessions.Find(id);

        public int Update(Session session)
        {
            _context.Sessions.Update(session);
            return _context.SaveChanges();
        }
    }



}
