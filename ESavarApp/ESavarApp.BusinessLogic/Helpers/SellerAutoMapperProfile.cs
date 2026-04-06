using AutoMapper;
using ESavarApp.Models;

namespace ESavarApp.BusinessLogic.Helpers
{
    public class SellerAutoMapperProfile : Profile
    {
        public SellerAutoMapperProfile()
        {
            CreateMap<DateTime, DateOnly>()
           .ConvertUsing(src => DateOnly.FromDateTime(src));

            CreateMap<DateOnly, DateTime>()
                .ConvertUsing(src => src.ToDateTime(TimeOnly.MinValue));

            CreateMap<Seller, SellerCreate>();

            CreateMap<SellerCreate, Seller>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore());

            CreateMap<SellerUpdate, Seller>()
                .ForMember(dest => dest.UpdatedDate,
                           opt => opt.MapFrom(_ => DateTime.Now));

            CreateMap<Seller, SellerUpdate>();
        }
    }
}
