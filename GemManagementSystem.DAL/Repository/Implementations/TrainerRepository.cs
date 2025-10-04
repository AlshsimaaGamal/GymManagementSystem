using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.DAL.Repository.Implementations
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly AppDbContext _context;
        public TrainerRepository(AppDbContext context)
        {
            _context = context;
        }
        public int Add(Trainer trainer)
        {
            _context.Trainers.Add(trainer);
            _context.SaveChanges();
            return trainer.Id;
        }

        public bool Delete(int id)
        {
            var trainer = _context.Trainers.Find(id);
            if (trainer == null)
                return false;

            _context.Trainers.Remove(trainer);
            return _context.SaveChanges() > 0;
        }

        public IEnumerable<Trainer> GetAll() => _context.Trainers.ToList();

        public Trainer? GetById(int id) => _context.Trainers.Find(id);

        public int Update(Trainer trainer)
        {
            _context.Trainers.Update(trainer);
            return _context.SaveChanges();
        }
    }



}
