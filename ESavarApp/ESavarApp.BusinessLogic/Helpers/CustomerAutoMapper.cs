using AutoMapper;
using ESavarApp.Models;

namespace ESavarApp.BusinessLogic.Helpers
{
    public class CustomerAutoMapper : Profile
    {
        public CustomerAutoMapper()
        {
            CreateMap<Customer, CustomerUpdate>();

            CreateMap<Customer, CustomerCreate>();

            CreateMap<CustomerCreate, Customer>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore());
            CreateMap<CustomerUpdate, Customer>()
                .ForMember(dest => dest.UpdatedDate, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.CustomerName, opt => opt.Condition(src =>
                    !string.IsNullOrWhiteSpace(src.CustomerName)))
                .ForMember(dest => dest.PhoneNumber, opt => opt.Condition(src =>
                    !string.IsNullOrWhiteSpace(src.PhoneNumber)))
                .ForMember(dest => dest.Balance, opt => opt.Condition(src =>
                    src.Balance.HasValue))
                .ForMember(dest => dest.Orders, opt => opt.Condition(src =>
                    src.Orders.HasValue))
                .ForMember(dest => dest.Status, opt => opt.Condition(src =>
                    !string.IsNullOrWhiteSpace(src.Status)));
            CreateMap<Customer, CustomerUpdate>()
                .ForMember(dest => dest.UpdatedDate, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<Customer, CustomerResponse>();
        }
    }
}
