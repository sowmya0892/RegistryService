using Amazon.S3;
using Newtonsoft.Json;
using RegistryService.Constants;
using RegistryService.Data.DBContext;
using RegistryService.Data.Entities;
using RegistryService.Data.Utility;
using System.Data;

namespace RegistryService.Data.DataSeeder
{
    /// <summary>
    /// Data Seed
    /// </summary>
    public class DataSeed 
    {
        /// <summary>
        /// The amazon s3
        /// </summary>
        private readonly IAmazonS3 _amazonS3;

        /// <summary>
        /// The seed data validation
        /// </summary>
        private readonly IDataSeedValidation _dataSeedValidation;

        /// <summary>
        /// The application database context
        /// </summary>
        private readonly RegistryDbContext _registryDbContext;


        /// <summary>
        /// Initializes a new instance of the <see cref="DataSeed"/> class.
        /// </summary>
        /// <param name="amazonS3">The amazon s3.</param>
        /// <param name="dataSeedValidation">The data seed validation.</param>
        /// <param name="registryDbContext">The registry database context.</param>
        public DataSeed(IAmazonS3 amazonS3, IDataSeedValidation dataSeedValidation, RegistryDbContext registryDbContext)
        {
            _amazonS3 = amazonS3;
            _dataSeedValidation = dataSeedValidation;
            _registryDbContext = registryDbContext;

        }

        /// <summary>
        /// Devices the status asynchronous.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="System.Data.DuplicateNameException"></exception>
        public async Task<int> DeviceStatusAsync()
        {
            var result = await DataSeederUtility.SeedData(_amazonS3, SeedDataFiles.DeviceStatusFile);
            if (!string.IsNullOrEmpty(result))
            {
                var deviceStatuses = JsonConvert.DeserializeObject<List<DeviceStatus>>(result) ?? new List<DeviceStatus>();
                // duplicate check within list                             
                if (deviceStatuses.GroupBy(n => n.Code).Any(c => c.Count() > 1))
                {                   
                    throw new DuplicateNameException(SeedDataFiles.DeviceStatusFile);
                }

                // duplicate check in database
                var newRecords = _dataSeedValidation.CheckDuplicateDeviceStatus(deviceStatuses ?? new List<DeviceStatus>());
                await _registryDbContext.AddRangeAsync(newRecords);
                return await _registryDbContext.SaveChangesAsync();

            }

            return 0;
        }
    }
}
