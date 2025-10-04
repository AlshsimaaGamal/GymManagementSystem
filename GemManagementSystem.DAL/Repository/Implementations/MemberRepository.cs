using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.DAL.Repository.Implementations
{
    public class MemberRepository : IMemberRepository
    {
        private readonly AppDbContext _context;
        public MemberRepository(AppDbContext context)
        {
            _context = context;
        }
        public int Add(Member member)
        {
            _context.Members.Add(member);
            _context.SaveChanges();
            return member.Id;
        }

        public bool Delete(int id)
        {
            var member = _context.Members.Find(id);
            if (member == null)
                return false;

            _context.Members.Remove(member);
            return _context.SaveChanges() > 0;
        }

        public IEnumerable<Member> GetAll() => _context.Members.ToList();

        public Member? GetById(int id) => _context.Members.Find(id);

        public int Update(Member member)
        {
            _context.Members.Update(member);
            return _context.SaveChanges();
        }
    }

}
