using GymManagementSystem.BLL.ViewModels.Trainers;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAll();
        TrainerViewModel? GetTrainerDetails(int trainerId);
        UpdateTrainerViewModel? GetTrainerToUpdate(int trainerId);
        bool CreateTrainer(CreateTrainerViewModel model);
        bool UpdateTrainer(int trainerId, UpdateTrainerViewModel model);
        bool DeleteTrainer(int trainerId);

    }
}
