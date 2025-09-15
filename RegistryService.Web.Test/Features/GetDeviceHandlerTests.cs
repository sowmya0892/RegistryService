using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RegistryService.Data.DBContext;
using RegistryService.Data.Entities;
using RegistryService.Features.GetDevice;
using RegistryService.Mappers;

namespace RegistryService.Web.Test.Features
{
    /// <summary>
    /// Get Device Handler Tests
    /// </summary>
    public class GetDeviceHandlerTests
    {
        /// <summary>
        /// Creates the database context.
        /// </summary>
        /// <returns></returns>
        private static RegistryDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<RegistryDbContext>()
                .UseInMemoryDatabase($"registry-tests-{Guid.NewGuid()}")
                .Options;

            return new RegistryDbContext(options);
        }

        /// <summary>
        /// Resolves the mapper.
        /// </summary>
        /// <returns></returns>
        private static IMapper ResolveMapper()
        {
            var loggerFactory = LoggerFactory.Create(b => { });
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new AutoMapperProfile());
            }, loggerFactory);

            var mapper = config.CreateMapper();
            return mapper;
        }

        /// <summary>
        /// Handles the when device exists returns mapped response.
        /// </summary>
        [Fact]
        public async Task Handle_WhenDeviceExists_ReturnsMappedResponse()
        {
            // Arrange
            await using var db = CreateDbContext();
            var mapper = ResolveMapper();
            var sut = new GetDeviceHandler(db, mapper);

            // Seed status (if you use a lookup table)
            var activeStatus = new DeviceStatus { Code = "Active", Name = "Active" };
            db.DeviceStatuses.Add(activeStatus);

            // Seed device
            var entity = new Device
            {
                DeviceId = "dev-001",
                Model = "ESP32",
                Owner = "Factory-A",
                Status = activeStatus
            };
            db.Devices.Add(entity);
            await db.SaveChangesAsync();

            var cmd = new GetDeviceCommand("dev-001");

            // Act
            var result = await sut.Handle(cmd, CancellationToken.None);

            // Assert
            result.Should().NotBeNull("existing device should be returned");
           
            result?.deviceModel?.DeviceId.Should().Be("dev-001");
        }

        /// <summary>
        /// Handles the when device missing returns null.
        /// </summary>
        [Fact]
        public async Task Handle_WhenDeviceMissing_ReturnsNull()
        {
            // Arrange
            await using var db = CreateDbContext();
            var mapper = ResolveMapper();
            var sut = new GetDeviceHandler(db, mapper);

            // Act
            var result = await sut.Handle(new GetDeviceCommand("missing-id"), CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }

        /// <summary>
        /// Handles the uses as no tracking does not attach entity.
        /// </summary>
        [Fact]
        public async Task Handle_UsesAsNoTracking_DoesNotAttachEntity()
        {
            await using var db = CreateDbContext();
            var mapper = ResolveMapper();
            var sut = new GetDeviceHandler(db, mapper);

            // Seed (this will track entities)
            var status = new DeviceStatus { Code = "Active", Name = "Active" };
            db.DeviceStatuses.Add(status);
            db.Devices.Add(new Device { DeviceId = "dev-nt", Model = "RPi4", Owner = "Ops", Status = status });
            await db.SaveChangesAsync();

            // Start the measurement from a clean slate
            db.ChangeTracker.Clear();
            var before = db.ChangeTracker.Entries().Count();

            var result = await sut.Handle(new GetDeviceCommand("dev-nt"), CancellationToken.None);
            result.Should().NotBeNull();

            var after = db.ChangeTracker.Entries().Count();
            after.Should().Be(before);
        }
    }
}
