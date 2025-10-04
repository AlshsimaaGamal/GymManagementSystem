using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.DAL.Repository.Implementations
{
    public class PlanRepository : IPlanRepository
    {
        private readonly AppDbContext _context;
        public PlanRepository(AppDbContext context)
        {
            _context = context;
        }
        public int Add(Plan plan)
        {
            _context.Plans.Add(plan);
            _context.SaveChanges();
            return plan.Id;
        }

        public bool Delete(int id)
        {
            var plan = _context.Plans.Find(id);
            if (plan == null)
                return false;

            _context.Plans.Remove(plan);
            return _context.SaveChanges() > 0;
        }
        public int Update(Plan plan)
        {
            _context.Plans.Update(plan);
            return _context.SaveChanges();
        }

        IEnumerable<Plan> IPlanRepository.GetAll() => _context.Plans.ToList();
        Plan? IPlanRepository.GetById(int id) => _context.Plans.Find(id);
    }
}
