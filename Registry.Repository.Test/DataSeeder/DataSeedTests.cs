using Amazon.S3;
using Amazon.S3.Model;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Newtonsoft.Json;
using RegistryService.Data.DataSeeder;
using RegistryService.Data.DBContext;
using RegistryService.Data.Entities;
using System.Data;
using System.Text;

namespace Registry.Repository.Test.DataSeeder
{
    /// <summary>
    /// Data Seed Tests
    /// </summary>
    public class DataSeedTests
    {
        Mock<IAmazonS3> _amazonS3;
        Mock<IDataSeedValidation> _seedDataValidation;
        Mock<AmazonS3Client> _mockS3Client;
        Mock<RegistryDbContext> _registryDbContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataSeedTests"/> class.
        /// </summary>
        public DataSeedTests()
        {
            var options = new DbContextOptionsBuilder<RegistryDbContext>()
                    .UseInMemoryDatabase(databaseName: "FekaConnectionString")
                    .Options;
            this._amazonS3 = new Mock<IAmazonS3>();
            this._seedDataValidation = new Mock<IDataSeedValidation>();
            this._mockS3Client = new Mock<AmazonS3Client>();
            this._registryDbContext = new Mock<RegistryDbContext>(options);
        }
        public DataSeed DataSeedConfig()
        {
            return new DataSeed(_amazonS3.Object, _seedDataValidation.Object, _registryDbContext.Object);
        }

        /// <summary>
        /// Devices the status asynchronous inserts new statuses and returns count.
        /// </summary>
        [Fact]
        public async Task DeviceStatusAsync_Inserts_New_Statuses_And_Returns_Count()
        {
            var service = DataSeedConfig();
            var validator = new Mock<IDataSeedValidation>();

            var payload = new[]
            {
            new DeviceStatus { Code = "Registered", Name = "Registered" },
            new DeviceStatus { Code = "Active",     Name = "Active" }
        };

            var newData = new[]
            {
                 new DeviceStatus { Code = "Enrolled", Name = "Enrolled" },
            };
            _amazonS3.Setup(x => x.GetObjectAsync(It.IsAny<GetObjectRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(
            new GetObjectResponse
            {
                BucketName = "S3test",
                ContentLength = 5,
                ResponseStream = new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(newData)))
            });
            validator.Setup(v => v.CheckDuplicateDeviceStatus(It.IsAny<List<DeviceStatus>>()))
                     .Returns(new List<DeviceStatus>(payload));

            _registryDbContext.Setup(x => x.AddRangeAsync(It.IsAny<DeviceStatus>()));
            _registryDbContext.Setup(m => m.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            var affected = await service.DeviceStatusAsync();

            affected.Should().Be(1);
        }

        /// <summary>
        /// Devices the status asynchronous duplicate codes in payload throws.
        /// </summary>
        [Fact]
        public async Task DeviceStatusAsync_DuplicateCodesInPayload_Throws()
        {
            var service = DataSeedConfig();
            var validator = new Mock<IDataSeedValidation>();

            var payload = new[]
            {
            new DeviceStatus { Code = "Active", Name = "Active" },
            new DeviceStatus { Code = "Active", Name = "Active (dup)" }
        };
            _amazonS3.Setup(x => x.GetObjectAsync(It.IsAny<GetObjectRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(
            new GetObjectResponse
            {
                BucketName = "S3test",
                ContentLength = 5,
                ResponseStream = new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload)))
            });
            validator.Verify(v => v.CheckDuplicateDeviceStatus(It.IsAny<List<DeviceStatus>>()), Times.Never);
            var act = async () => await service.DeviceStatusAsync();
            await act.Should().ThrowAsync<DuplicateNameException>();
        }

        /// <summary>
        /// Devices the status asynchronous all duplicates in database returns0 and does not insert.
        /// </summary>
        [Fact]
        public async Task DeviceStatusAsync_AllDuplicatesInDb_Returns0_And_DoesNotInsert()
        {
            var service = DataSeedConfig();
            var s3 = new Mock<IAmazonS3>();
            var validator = new Mock<IDataSeedValidation>();

            var payload = new[]
            {
            new DeviceStatus { Code = "Registered", Name = "Registered" }, // duplicate of existing
        };
            _amazonS3.Setup(x => x.GetObjectAsync(It.IsAny<GetObjectRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(
           new GetObjectResponse
           {
               BucketName = "S3test",
               ContentLength = 5,
               ResponseStream = new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload)))
           });

            validator.Setup(v => v.CheckDuplicateDeviceStatus(It.IsAny<List<DeviceStatus>>()))
                     .Returns(new List<DeviceStatus>());
            var affected = await service.DeviceStatusAsync();
            affected.Should().Be(0);
        }
    }

}
