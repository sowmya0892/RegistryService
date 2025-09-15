using AutoMapper;
using RegistryService.Data.Entities;
using RegistryService.Features.GetDevice;
using RegistryService.Features.RegisterDevice;
using RegistryService.Features.UpdateDeviceStatus;
using RegistryService.Models;
using System.Text.Json;

namespace RegistryService.Mappers
{
    /// <summary>
    /// Auto Mapper
    /// </summary>
    /// <seealso cref="AutoMapper.Profile" />
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<RegisterDeviceCommand, Device>()
           .ForMember(d => d.Id, opt => opt.Ignore())
           .ForMember(d => d.Status, opt => opt.Ignore());
          
            CreateMap<Device, DeviceModel>();

            CreateMap<Device, RegisterDeviceResponse>()
          .ForCtorParam("deviceModel", opt => opt.MapFrom(src => src));

            CreateMap<Device, GetDeviceResponse>()
         .ForCtorParam("deviceModel", opt => opt.MapFrom(src => src));

            CreateMap<Device, UpdateDeviceStatusResponse>()
         .ForCtorParam("deviceModel", opt => opt.MapFrom(src => src));
        }
    }
}
