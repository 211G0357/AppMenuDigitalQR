using AppMenuDigitalQR.Models.DTOs;
using AppMenuDigitalQR.Models.Entities;
using AutoMapper;

namespace AppMenuDigitalQR.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            CreateMap(typeof(RegistroDTO), typeof(Usuarios));
            CreateMap<Usuarios, RegistroDTO>();
            //Agregar mapeos de los demas DTOs
        }
    }
}
