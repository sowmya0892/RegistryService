using RegistryService.Data.Entities;

namespace RegistryService.Data.DataSeeder
{
    public interface IDataSeedValidation
    {
        List<DeviceStatus> CheckDuplicateDeviceStatus(List<DeviceStatus> deviceStatuses);
    }
}
