using AutoMapper;
using ESavarApp.Models;

namespace ESavarApp.BusinessLogic.Helpers
{
    public class OrderAutoMapper : Profile
    {
        public OrderAutoMapper() 
        {
            CreateMap<Order, OrderCreate>();

            CreateMap<OrderCreate, Order>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now));
            CreateMap<Order, OrderUpdate>()
                .ForMember(dest => dest.BillingName, opt => opt.Condition(src => !string.IsNullOrEmpty(src.BillingName)))
                .ForMember(dest => dest.Date, opt => opt.Condition(src => src.Date.HasValue))
                .ForMember(dest => dest.PaymentStatus, opt => opt.Condition(src => !string.IsNullOrEmpty(src.PaymentStatus)))
                .ForMember(dest => dest.Total, opt => opt.Condition(src => src.Total > 0))
                .ForMember(dest => dest.PaymentMethod, opt => opt.Condition(src => !string.IsNullOrEmpty(src.PaymentMethod)))
                .ForMember(dest => dest.OrderStatus, opt => opt.Condition(src => !string.IsNullOrEmpty(src.OrderStatus)))
                .ForMember(dest => dest.UpdateDate, opt => opt.MapFrom(src => DateTime.Now));
            CreateMap<OrderUpdate, Order>();
            CreateMap<Order, OrderResponse>();
        }
    }
}
