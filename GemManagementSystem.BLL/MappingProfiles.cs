using AutoMapper;
using GymManagementSystem.BLL.ViewModels.Sessions;
using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.BLL
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.AvailableSlots, opt => opt.Ignore());

            CreateMap<Session, CreateSessionViewModel>().ReverseMap();

        }
    }
}
