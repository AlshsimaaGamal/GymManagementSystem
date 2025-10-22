using AutoMapper;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Sessions;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.BLL.Services.Implementations
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public bool CreateSession(CreateSessionViewModel sessionVM)
        {
            if (!CanCreateSession(sessionVM))
                return false;

            var session = _mapper.Map<CreateSessionViewModel, Session>(sessionVM);
            _unitOfWork.SessionRepository.Add(session);
            return _unitOfWork.Save() > 0;
        }
        public bool DeleteSession(int sessionId)
        {
            var session = _unitOfWork.SessionRepository.GetById(sessionId);
            if (!CanDeleteSession(session))
                return false;

            _unitOfWork.SessionRepository.Delete(session!);
            _unitOfWork.Save();
            return true;

        }
        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var sessions = _unitOfWork.SessionRepository.GetAllWithDetails();
            if (sessions == null || !sessions.Any())
                return new List<SessionViewModel>();

            var sessionsVM = _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(sessions);
            foreach (var session in sessionsVM)
                session.AvailableSlots = _unitOfWork.SessionRepository.GetCountOfBookSlots(session.Id);

            return sessionsVM;
        }
        public SessionViewModel? GetSessionDetails(int sessionId)
        {
            var session = _unitOfWork.SessionRepository.GetById(sessionId);
            if (session == null)
                return null;
            var sessionVM = _mapper.Map<Session, SessionViewModel>(session);
            sessionVM.AvailableSlots = _unitOfWork.SessionRepository.GetCountOfBookSlots(sessionId);
            return sessionVM;
        }
        public bool UpdateSession(int sessionId, UpdateSessionViewModel sessionVM)
        {
            var session = _unitOfWork.SessionRepository.GetById(sessionId);
            if (!CanUpdateSession(session))
                return false;


            session!.Description = sessionVM.Description;
            session!.TrainerId = sessionVM.TrainerId;
            session!.StartData = sessionVM.StartDate;
            session!.EndDate = sessionVM.EndDate;
            session.UpdatedAt = DateTime.Now;

            _unitOfWork.SessionRepository.Update(session);
            return _unitOfWork.Save() > 0;
        }
        public UpdateSessionViewModel? GetSessionToUpdate(int sessionId)
        {
            var session = _unitOfWork.Repository<Session>().GetById(sessionId);
            if (!CanUpdateSession(session))
                return null;

            return _mapper.Map<UpdateSessionViewModel>(session);
        }
        public IEnumerable<TrainerSelectViewModel> GetTrainersForDropDown()
        {
            var trainers = _unitOfWork.Repository<Trainer>().GetAll();
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }
        public IEnumerable<CategorySelectViewModel> GetCategoriesForDropDown()
        {

            var categories = _unitOfWork.Repository<Category>().GetAll();
            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(categories);
        }
        private bool CanCreateSession(CreateSessionViewModel sessionVM)
        {
            var categoryExist = _unitOfWork.Repository<Category>().GetById(sessionVM.CategoryId);
            if (categoryExist == null)
                return false;

            var TrainerExist = _unitOfWork.Repository<Trainer>().GetById(sessionVM.TrainerId);
            if (TrainerExist == null)
                return false;

            if (sessionVM.EndDate < sessionVM.StartDate)
                return false;

            if (sessionVM.Capacity < 0 || sessionVM.Capacity > 25)
                return false;

            return true;
        }
        private bool CanUpdateSession(Session? session)
        {
            if (session == null)
                return false;

            // session Compete
            if (session.EndDate < DateTime.Now)
                return false;

            // session started
            if (session.StartData <= DateTime.Now)
                return false;

            // has active booking
            var hasActiveBooking = _unitOfWork.SessionRepository.GetCountOfBookSlots(session.Id) > 0;
            if (hasActiveBooking)
                return false;

            return true;
        }
        private bool CanDeleteSession(Session? session)
        {
            if (session == null)
                return false;

            // session upcoming
            if (session.StartData > DateTime.Now)
                return false;

            // session started
            if (session.StartData <= DateTime.Now && session.EndDate > DateTime.Now)
                return false;

            // has active booking
            var hasActiveBooking = _unitOfWork.SessionRepository.GetCountOfBookSlots(session.Id) > 0;
            if (hasActiveBooking)
                return false;

            return true;
        }
    }
}
