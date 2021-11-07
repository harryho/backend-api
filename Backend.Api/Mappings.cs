using AutoMapper;
using Backend.Api.Dtos;
using Backend.Api.Models;

namespace Backend.Api
{
    public class Mappings
    {
        readonly static IMapper mapper = null;

        static Mappings()
        {
            if (mapper == null)
            {
                mapper = new MapperConfiguration(cfg =>
                {
                    #region customer
                    cfg.CreateMap<Customer, CustomerDto>().ReverseMap();
                    cfg.CreateMap<Customer, CreateCustomerDto>().ReverseMap();
                    cfg.CreateMap<Customer, UpdateCustomerDto>().ReverseMap();
                    #endregion
                }).CreateMapper();
            }
        }

        public static IMapper Mapper { get { return mapper; } }
    }
}
