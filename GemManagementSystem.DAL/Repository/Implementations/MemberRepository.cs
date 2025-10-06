using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.DAL.Repository.Implementations
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly AppDbContext _context;
        public MemberRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
    }

}
