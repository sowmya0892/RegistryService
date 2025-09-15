using RegistryService.Data.DBContext;
using RegistryService.Data.Entities;

namespace RegistryService.Data.DataSeeder
{
    /// <summary>
    /// Data Seed Validation
    /// </summary>
    /// <seealso cref="RegistryService.Data.DataSeeder.IDataSeedValidation" />
    public class DataSeedValidation : IDataSeedValidation
    {
        /// <summary>
        /// The registry database context
        /// </summary>
        private readonly RegistryDbContext _registryDbContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataSeedValidation"/> class.
        /// </summary>
        /// <param name="registryDbContext">The registry database context.</param>
        public DataSeedValidation(RegistryDbContext registryDbContext) 
        { 
            _registryDbContext = registryDbContext;
        }

        public List<DeviceStatus> CheckDuplicateDeviceStatus(List<DeviceStatus> deviceStatuses)
        {
            var deviceStatusesFromDB = _registryDbContext.DeviceStatuses;
            var filteredData = deviceStatuses.Where(r => !deviceStatusesFromDB
                               .Any(x => x.Code == r.Code || x.Name.ToLower() == r.Name.ToLower())).ToList();
            return filteredData;
        }

    }
}
