using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.DAL.Repository.Implementations
{
    public class BookingRepository : GenericRepository<MemberSession>, IBookingRepository
    {
        private readonly AppDbContext _context;

        public BookingRepository(AppDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }
        public IEnumerable<MemberSession> GetBySessionId(int sessionId)
        {
            return _context.MemberSessions
                .Include(X => X.Member).Where(X => X.SessionId == sessionId).ToList();
        }

    }
}
