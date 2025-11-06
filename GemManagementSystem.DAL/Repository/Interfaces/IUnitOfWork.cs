using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.DAL.Repository.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity, new();
        public IBookingRepository BookingRepository { get; }
        ISessionRepository SessionRepository { get; }
        IMembershipRepository MembershipRepository { get; }
        int Save();
    }
}
