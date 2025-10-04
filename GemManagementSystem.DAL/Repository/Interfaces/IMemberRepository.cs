using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.DAL.Repository.Interfaces
{
    public interface IMemberRepository
    {
        Member? GetById(int id);
        IEnumerable<Member> GetAll();
        int Add(Member member);
        int Update(Member member);
        bool Delete(int id);
    }
}
