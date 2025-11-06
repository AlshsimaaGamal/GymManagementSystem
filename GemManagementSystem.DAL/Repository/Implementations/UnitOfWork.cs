using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.DAL.Repository.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly Dictionary<Type, object> _repositories = new();
        public ISessionRepository SessionRepository { get; }
        public IBookingRepository BookingRepository { get; }
        public IMembershipRepository MembershipRepository { get; }
        public UnitOfWork(AppDbContext context, ISessionRepository sessionRepository, IBookingRepository bookingRepository, IMembershipRepository membershipRepository)
        {
            _context = context;
            SessionRepository = sessionRepository;
            BookingRepository = bookingRepository;
            MembershipRepository = membershipRepository;
        }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity, new()
        {
            var entityType = typeof(TEntity);
            if (_repositories.TryGetValue(entityType, out var repo))
                return (IGenericRepository<TEntity>)repo;


            var newRepo = new GenericRepository<TEntity>(_context);
            _repositories[entityType] = newRepo;
            return newRepo;
        }


        public int Save() => _context.SaveChanges();
        public void Dispose() => _context.Dispose();
    }
}
