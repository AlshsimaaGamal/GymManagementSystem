using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Analytics;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.BLL.Services.Implementations
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public AnalyticsViewModel GetAnalyticsData()
        {
            var sessions = _unitOfWork.SessionRepository.GetAll();
            return new AnalyticsViewModel()
            {
                ActiveMembers = _unitOfWork.Repository<MemberShip>().GetAll().Count(x => x.EndDate >= DateTime.Now),
                TotalMembers = _unitOfWork.Repository<Member>().GetAll().Count(),
                TotalTrainers = _unitOfWork.Repository<Trainer>().GetAll().Count(),
                UpcomingSessions = sessions.Count(x => x.StartData > DateTime.Now),
                OngoingSessions = sessions.Count(x => x.StartData <= DateTime.Now && x.EndDate >= DateTime.Now),
                CompletedSessions = sessions.Count(x => x.EndDate < DateTime.Now)
            };
        }
    }
}
