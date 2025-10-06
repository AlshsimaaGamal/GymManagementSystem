using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.DAL.Repository.Implementations
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        private readonly AppDbContext _context;
        public PlanRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
