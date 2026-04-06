using AutoMapper;
using ESavarApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.BusinessLogic.Helpers
{
    public class CheckOutAutoMapper : Profile
    {
        public CheckOutAutoMapper() 
        {
            CreateMap<CheckOutDB, CheckOutUpdateRequest>().ReverseMap();

            CreateMap<CheckOutDB, CheckOutResponse>().ReverseMap();
        }
    }
}
