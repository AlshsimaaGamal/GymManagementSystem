using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.DAL.Repository.Interfaces
{
    public interface ITrainerRepository
    {
        Trainer? GetById(int id);
        IEnumerable<Trainer> GetAll();
        int Add(Trainer trainer);
        int Update(Trainer trainer);
        bool Delete(int id);
    }
}
