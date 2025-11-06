using AutoMapper;
using GymManagementSystem.BLL.ViewModels.Members;
using GymManagementSystem.BLL.ViewModels.MemberShips;
using GymManagementSystem.BLL.ViewModels.Plans;
using GymManagementSystem.BLL.ViewModels.Sessions;
using GymManagementSystem.BLL.ViewModels.Trainers;
using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.BLL
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            #region Session
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.AvailableSlots, opt => opt.Ignore());

            CreateMap<UpdateSessionViewModel, Session>().ReverseMap();
            CreateMap<Session, CreateSessionViewModel>().ReverseMap();
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>()
                    .ForMember(dist => dist.Name, opt => opt.MapFrom(src => src.CategoryName));

            #endregion

            #region Plan
            CreateMap<Plan, PlanViewModel>().ReverseMap();
            CreateMap<Plan, UpdatePlanViewModel>().ReverseMap();
            #endregion

            #region Trainer
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialties))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address != null ? $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}" : null));

            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Streat, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));



            CreateMap<CreateTrainerViewModel, Trainer>()
               .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
               {
                   BuildingNumber = src.BuildingNumber,
                   Street = src.Streat,
                   City = src.City
               }));
            #endregion

            #region Health Record
            CreateMap<HealthRecord, HealthRecordViewModel>().ReverseMap();
            #endregion

            #region Member

            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.PlanName, opt => opt.Ignore())
                .ForMember(dest => dest.MemberShipEndDate, opt => opt.Ignore())
                .ForMember(dest => dest.MemberShipStartDate, opt => opt.Ignore())
                .ForMember(dest => dest.PhotoUrl, opt => opt.MapFrom(src => src.PhotoUrl))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address != null ? $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}" : null));


            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.MemberId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.PhotoUrl, opt => opt.MapFrom(src => src.PhotoUrl))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src =>
                    src.Address != null ? src.Address.BuildingNumber : 0))
                .ForMember(dest => dest.Streat, opt => opt.MapFrom(src =>
                    src.Address != null ? src.Address.Street : string.Empty))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src =>
                    src.Address != null ? src.Address.City : string.Empty));


            CreateMap<CreateMemberViewModel, Member>()
               .ForMember(dest => dest.HealthRecord, opt => opt.MapFrom(src => new HealthRecord
               {
                   Weight = src.Weight,
                   Height = src.Height,
                   BloodType = src.BloodType,
                   Note = src.Note
               }))
               .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
               {
                   BuildingNumber = src.BuildingNumber,
                   Street = src.Streat,
                   City = src.City
               }));


            CreateMap<Member, MemberSelectListViewModel>();
            #endregion

            #region MemberShip
            CreateMap<MemberShip, MemberShipForMemberViewModel>()
                     .ForMember(dist => dist.MemberName, Option => Option.MapFrom(Src => Src.Member.Name))
                     .ForMember(dist => dist.PlanName, Option => Option.MapFrom(Src => Src.Plan.Name))
                     .ForMember(dist => dist.StartDate, Option => Option.MapFrom(X => X.CreatedAt));

            CreateMap<MemberShip, MemberShipViewModel>()
                     .ForMember(dist => dist.MemberName, Option => Option.MapFrom(Src => Src.Member.Name))
                     .ForMember(dist => dist.PlanName, Option => Option.MapFrom(Src => Src.Plan.Name))
                                          .ForMember(dist => dist.StartDate, Option => Option.MapFrom(X => X.CreatedAt));

            CreateMap<CreateMemberShipViewModel, MemberShip>();
            CreateMap<Plan, PlanSelectListViewModel>();

            #endregion
        }
    }
}
