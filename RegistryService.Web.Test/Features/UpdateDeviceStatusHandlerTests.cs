using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RegistryService.Data.DBContext;
using RegistryService.Data.Entities;
using RegistryService.Features.UpdateDeviceStatus;
using RegistryService.Mappers;

namespace RegistryService.Web.Test.Features
{
    /// <summary>
    /// Update Device Status Handler Tests
    /// </summary>
    public class UpdateDeviceStatusHandlerTests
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
        /// Mocks the logger.
        /// </summary>
        /// <returns></returns>
        private static Mock<ILogger<UpdateDeviceStatusHandler>> MockLogger() => new();

        /// <summary>
        /// Handles the valid status updates status and returns mapped response.
        /// </summary>
        [Fact]
        public async Task Handle_ValidStatus_UpdatesStatusAndReturnsMappedResponse()
        {
            // Arrange
            await using var db = CreateDbContext();

            var registered = new DeviceStatus { Code = "Registered", Name = "Registered" };
            var active = new DeviceStatus { Code = "Active", Name = "Active" };
            db.DeviceStatuses.AddRange(registered, active);

            var device = new Device
            {
                DeviceId = "dev-1",
                Model = "ESP32",
                Owner = "Factory-A",
                StatusId = registered.Id,
                RegisteredAt = DateTimeOffset.UtcNow.AddDays(-1),
                UpdatedAt = DateTimeOffset.UtcNow.AddDays(-1)
            };
            db.Devices.Add(device);
            await db.SaveChangesAsync();

            var mapper = ResolveMapper();
            var logger = MockLogger();
            var sut = new UpdateDeviceStatusHandler(db, mapper, logger.Object);

            var cmd = new UpdateDeviceStatusCommand("dev-1", "Active");

            // Act
            var before = DateTimeOffset.UtcNow;
            var resp = await sut.Handle(cmd, CancellationToken.None);
            var after = DateTimeOffset.UtcNow;

            // Assert (response)
            resp.Should().NotBeNull();
            resp.deviceModel.Should().NotBeNull();
            resp.deviceModel!.DeviceId.Should().Be("dev-1");

            // Assert (DB state)
            var updated = await db.Devices.Include(d => d.Status)
                                          .SingleAsync(d => d.DeviceId == "dev-1");
            updated.Status!.Code.Should().Be("Active");
            updated.UpdatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
        }

        /// <summary>
        /// Handles the device not found throws key not found exception.
        /// </summary>
        [Fact]
        public async Task Handle_DeviceNotFound_ThrowsKeyNotFoundException()
        {
            // Arrange
            await using var db = CreateDbContext();
            // Seed a valid status so only device-not-found is tested
            db.DeviceStatuses.Add(new DeviceStatus { Code = "Active", Name = "Active" });
            await db.SaveChangesAsync();

            var mapper = ResolveMapper();
            var logger = MockLogger();
            var sut = new UpdateDeviceStatusHandler(db, mapper, logger.Object);

            var cmd = new UpdateDeviceStatusCommand("missing-dev", "Active");

            // Act
            var act = async () => await sut.Handle(cmd, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<KeyNotFoundException>()
                     .WithMessage("*missing-dev*");
        }

        /// <summary>
        /// Handles the invalid status code throws argument exception.
        /// </summary>
        [Fact]
        public async Task Handle_InvalidStatusCode_ThrowsArgumentException()
        {
            // Arrange
            await using var db = CreateDbContext();

            // Seed a device + one known status, but not the one we'll request
            var registered = new DeviceStatus { Code = "Registered", Name = "Registered" };
            db.DeviceStatuses.Add(registered);

            db.Devices.Add(new Device
            {
                DeviceId = "dev-2",
                Model = "RPi4",
                Owner = "Ops",
                StatusId = registered.Id,
                RegisteredAt = DateTimeOffset.UtcNow.AddDays(-2),
                UpdatedAt = DateTimeOffset.UtcNow.AddDays(-2)
            });

            await db.SaveChangesAsync();

            var mapper = ResolveMapper();
            var logger = MockLogger();
            var sut = new UpdateDeviceStatusHandler(db, mapper, logger.Object);

            var cmd = new UpdateDeviceStatusCommand("dev-2", "NonExistentStatus");

            // Act
            var act = async () => await sut.Handle(cmd, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>()
                     .WithMessage("*NonExistentStatus*");

            // DB unchanged
            var entity = await db.Devices.Include(d => d.Status).SingleAsync(d => d.DeviceId == "dev-2");
            entity.Status!.Code.Should().Be("Registered");
        }
    }

}
