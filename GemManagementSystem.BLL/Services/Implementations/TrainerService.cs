using AutoMapper;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Trainers;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repository.Interfaces;

namespace GymManagementSystem.BLL.Services.Implementations
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public TrainerService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public TrainerViewModel? GetTrainerDetails(int id)
        {
            var trainer = _unitOfWork.Repository<Trainer>().GetById(id);
            if (trainer == null)
                return null;
            var trainerVM = _mapper.Map<Trainer, TrainerViewModel>(trainer);
            return trainerVM;
        }

        public IEnumerable<TrainerViewModel> GetAll()
        {
            var trainers = _unitOfWork.Repository<Trainer>().GetAll();
            if (trainers == null || !trainers.Any())
                return Enumerable.Empty<TrainerViewModel>();

            var trainersVM = _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(trainers);
            return trainersVM;
        }


        public UpdateTrainerViewModel? GetTrainerToUpdate(int trainerId)
        {
            var trainer = _unitOfWork.Repository<Trainer>().GetById(trainerId);
            if (trainer == null)
                return null;

            var model = _mapper.Map<UpdateTrainerViewModel>(trainer);
            return model;
        }

        public bool CreateTrainer(CreateTrainerViewModel model)
        {
            if (IsEmailExist(model.Email) || IsPhoneExist(model.Phone))
                return false;

            var trainer = _mapper.Map<CreateTrainerViewModel, Trainer>(model);
            _unitOfWork.Repository<Trainer>().Add(trainer);
            return _unitOfWork.Save() > 0;
        }
        public bool UpdateTrainer(int trainerId, UpdateTrainerViewModel model)
        {
            var trainer = _unitOfWork.Repository<Trainer>().GetById(trainerId);
            if (trainer == null)
                return false;
            if (trainer.Email != model.Email && IsEmailExist(model.Email))
                return false;
            if (trainer.Phone != model.Phone && IsPhoneExist(model.Phone))
                return false;

            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Address.BuildingNumber = model.BuildingNumber;
            trainer.Address.Street = model.Streat;
            trainer.Address.City = model.City;
            trainer.Specialties = model.Specialties;
            _unitOfWork.Repository<Trainer>().Update(trainer);
            return _unitOfWork.Save() > 0;
        }
        public bool DeleteTrainer(int trainerId)
        {
            var trainer = _unitOfWork.Repository<Trainer>().GetById(trainerId);
            if (trainer == null)
                return false;

            var hasActiveSessions = _unitOfWork.Repository<Session>()
                .GetAll().Any(ts => ts.TrainerId == trainerId);

            if (hasActiveSessions)
                return false;

            _unitOfWork.Repository<Trainer>().Delete(trainer);
            return _unitOfWork.Save() > 0;
        }


        private bool IsEmailExist(string email)
               => _unitOfWork.Repository<Trainer>().GetAll().Any(x => x.Email == email);
        private bool IsPhoneExist(string phone)
            => _unitOfWork.Repository<Trainer>().GetAll().Any(x => x.Phone == phone);

    }
}
