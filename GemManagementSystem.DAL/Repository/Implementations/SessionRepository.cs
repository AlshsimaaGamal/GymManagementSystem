using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.DAL.Repository.Implementations
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly AppDbContext _context;

        public SessionRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Session> GetAllWithDetails() => _context.Sessions.Include(x => x.Trainer).Include(x => x.Category).ToList();
        public int GetCountOfBookSlots(int sessionId) => _context.MemberSessions.Count(x => x.SessionId == sessionId);
    }
}
