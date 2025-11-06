using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.DAL.Repository.Implementations
{
    public class MembershipRepository : GenericRepository<MemberShip>, IMembershipRepository
    {
        private readonly AppDbContext _context;

        public MembershipRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<MemberShip> GetAllMembershipsWithMemberAndPlan(Func<MemberShip, bool> predicate)
        {
            return _context.Set<MemberShip>().Include(X => X.Plan).Include(X => X.Member).Where(predicate).ToList();
        }
    }
}
