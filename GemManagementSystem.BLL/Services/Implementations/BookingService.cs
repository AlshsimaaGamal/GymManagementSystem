using AutoMapper;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Booking;
using GymManagementSystem.BLL.ViewModels.Members;
using GymManagementSystem.BLL.ViewModels.Sessions;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.BLL.Services.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BookingService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public bool CancelBooking(int memberId, int sessionId)
        {
            try
            {
                var session = _unitOfWork.SessionRepository.GetById(sessionId);
                if (session is null || session.StartData <= DateTime.Now)
                    return false;

                var booking = _unitOfWork.BookingRepository.GetAll()
                    .Where(X => X.SessionId == sessionId && X.MemberId == memberId).FirstOrDefault();

                if (booking is null)
                    return false;
                _unitOfWork.BookingRepository.Delete(booking);
                return _unitOfWork.Save() > 0;
            }
            catch
            {
                return false;
            }
        }
        public bool CreateNewBooking(CreateBookingViewModel model)
        {
            try
            {
                var session = _unitOfWork.SessionRepository.GetById(model.SessionId);
                if (session is null || session.StartData <= DateTime.Now)
                    return false;

                var hasActiveMembership = _unitOfWork.MembershipRepository.GetAll().
                    Any(x => x.MemberId == model.MemberId && x.EndDate > DateTime.Now);
                if (!hasActiveMembership) return false;

                var HasAvailableSolts = session.Capacity - _unitOfWork.SessionRepository.GetCountOfBookSlots(model.SessionId);
                if (HasAvailableSolts == 0) return false;
                _unitOfWork.BookingRepository.Add(new MemberSession()
                {
                    MemberId = model.MemberId,
                    SessionId = model.SessionId,
                    IsAttended = false
                });

                return _unitOfWork.Save() > 0;
            }
            catch
            {
                return false;
            }
        }
        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var bookings = _unitOfWork.SessionRepository
                .GetAllSessionsWithTrainerAndCategory(X => X.EndDate >= DateTime.Now)
                .OrderByDescending(X => X.StartData);

            if (!bookings.Any())
                return null!;
            var MappedSession = _mapper.Map<IEnumerable<SessionViewModel>>(bookings);
            foreach (var item in MappedSession)
            {
                item.AvailableSlots = item.Capacity - _unitOfWork.SessionRepository.GetCountOfBookSlots(item.Id);
            }
            return MappedSession;
        }
        public IEnumerable<MemberForSessionViewModel> GetMembersForUpcomingBySessionId(int sessionId)
        {
            var MemberForSession = _unitOfWork.BookingRepository.GetBySessionId(sessionId);
            return MemberForSession.Select(X => new MemberForSessionViewModel
            {
                MemberId = X.MemberId,
                SessionId = sessionId,
                MemberName = X.Member.Name,
                BookingDate = X.CreatedAt.ToString()
            });
        }
        public IEnumerable<MemberForSessionViewModel> GetMembersForOngoingBySessionId(int sessionId)
        {
            var MemberForSession = _unitOfWork.BookingRepository.GetBySessionId(sessionId);
            return MemberForSession.Select(X => new MemberForSessionViewModel
            {
                MemberId = X.MemberId,
                SessionId = sessionId,
                MemberName = X.Member.Name,
                BookingDate = X.CreatedAt.ToString(),
                IsAttended = X.IsAttended
            });
        }
        public IEnumerable<MemberSelectListViewModel> GetMembersForDropDown(int sessionId)
        {
            var bookedMemberIds = _unitOfWork.Repository<MemberSession>()
                                   .GetAll().Where(x => x.SessionId == sessionId)
                                   .Select(x => x.MemberId)
                                   .ToList();

            var availableMembers = _unitOfWork.Repository<Member>().GetAll().Where(x => !bookedMemberIds.Contains(x.Id));

            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(availableMembers);
        }
        public bool MemberAttended(int memberId, int sessionId)
        {
            try
            {
                var memberSession = _unitOfWork.Repository<MemberSession>()
                                           .GetAll().Where(X => X.MemberId == memberId && X.SessionId == sessionId)
                                           .FirstOrDefault();
                if (memberSession is null) return false;

                memberSession.IsAttended = true;
                memberSession.UpdatedAt = DateTime.Now;
                _unitOfWork.Repository<MemberSession>().Update(memberSession);
                return _unitOfWork.Save() > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
