
using AutoMapper;
using GymManagement.PL.ViewModels;
using GymManagment.BLL.Controllers;
using GymManagment.DAL.Data.Models;

namespace GymManagment.BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Session, SessionViewModel>()
                    .ForMember(dest => dest.CategoryName,opt => opt.MapFrom(s => s.Category.CategoryName))
                    .ForMember(dest => dest.TrainerName , opt => opt.MapFrom(s => s.Trainer.Name));


            CreateMap<CreateSessionViewModel, Session>().ReverseMap();
            CreateMap<Trainer, TrainerSelectViewModel>().ReverseMap();
            CreateMap<Category, CategorySelectViewModel>().ReverseMap();

            CreateMap<Session, SessionDetailsViewModel>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(s => s.Category.CategoryName))
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(s => s.Trainer.Name));
            CreateMap<Session, UpdateSessionViewModel>();

        }
    }
}
