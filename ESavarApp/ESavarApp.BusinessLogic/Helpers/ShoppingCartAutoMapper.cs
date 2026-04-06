using AutoMapper;
using ESavarApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.BusinessLogic.Helpers
{
    public class ShoppingCartAutoMapper : Profile
    {
        public ShoppingCartAutoMapper() 
        {
            CreateMap<ShoppingCart,ShoppingCartCreateRequest>();

            CreateMap<ShoppingCartCreateRequest,ShoppingCart>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.UpdatedDate, opt => opt.MapFrom(src => DateTime.Now));
            CreateMap<ShoppingCartUpdateRequest, ShoppingCart>();
            CreateMap<ShoppingCart, ShoppingCartUpdateRequest>();
            CreateMap<ShoppingCart, ShoppingCartResponse>();
        }
    }
}
