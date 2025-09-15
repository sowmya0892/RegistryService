using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RegistryService.Constants;
using RegistryService.Data.DBContext;
using RegistryService.Data.Entities;
using RegistryService.Features.RegisterDevice;
using RegistryService.Mappers;

namespace RegistryService.Web.Test.Features
{

    /// <summary>
    /// Register Device Handler Tests
    /// </summary>
    public class RegisterDeviceHandlerTests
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
        /// Handles the new device registers with default status and returns response.
        /// </summary>
        [Fact]
        public async Task Handle_NewDevice_RegistersWithDefaultStatus_AndReturnsResponse()
        {
            // Arrange
            await using var db = CreateDbContext();

            // Seed default "Registered" status
            var registered = new DeviceStatus { Code = RegistryServiceConstants.DeviceStatus.Registered, Name = "Registered" };
            db.DeviceStatuses.Add(registered);
            await db.SaveChangesAsync();

            var mapper = ResolveMapper();
            var logger = new Mock<ILogger<RegisterDeviceHandler>>();
            var sut = new RegisterDeviceHandler(db, mapper, logger.Object);

            var cmd = new RegisterDeviceCommand();
            cmd.DeviceId = "dev-001";
            cmd.Model = "ESP32";
            cmd.Owner = "Factory-A";


            // Act
            var before = DateTimeOffset.UtcNow;
            var resp = await sut.Handle(cmd, CancellationToken.None);
            var after = DateTimeOffset.UtcNow;

            // Assert (response)
            resp.Should().NotBeNull();
            resp.deviceModel.Should().NotBeNull();
            resp.deviceModel!.DeviceId.Should().Be("dev-001");

            // Assert (DB entity)
            var entity = await db.Devices
                .Include(d => d.Status)
                .SingleAsync(d => d.DeviceId == "dev-001");

            entity.StatusId.Should().Be(registered.Id);
            entity.Status.Should().NotBeNull();
            entity.Status!.Code.Should().Be(RegistryServiceConstants.DeviceStatus.Registered);

            entity.RegisteredAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
            entity.UpdatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);

            // No duplicates
            (await db.Devices.CountAsync(d => d.DeviceId == "dev-001")).Should().Be(1);
        }

        /// <summary>
        /// Handles the re register updates updated at and does not create duplicate.
        /// </summary>
        [Fact]
        public async Task Handle_ReRegister_UpdatesUpdatedAt_AndDoesNotCreateDuplicate()
        {
            // Arrange
            await using var db = CreateDbContext();

            var registered = new DeviceStatus { Code = RegistryServiceConstants.DeviceStatus.Registered, Name = "Registered" };
            db.DeviceStatuses.Add(registered);

            var existing = new Device
            {
                DeviceId = "dev-002",
                Model = "RPi4",
                Owner = "Ops",
                StatusId = registered.Id,
                RegisteredAt = DateTimeOffset.UtcNow.AddDays(-2),
                UpdatedAt = DateTimeOffset.UtcNow.AddDays(-2),
            };
            db.Devices.Add(existing);
            await db.SaveChangesAsync();

            var oldUpdatedAt = existing.UpdatedAt;

            var mapper = ResolveMapper();
            var logger = new Mock<ILogger<RegisterDeviceHandler>>();
            var sut = new RegisterDeviceHandler(db, mapper, logger.Object);

            var cmd = new RegisterDeviceCommand();
            cmd.DeviceId = "dev-002";
            cmd.Model = "RPi4";
            cmd.Owner = "Ops";

            // Act
            var resp = await sut.Handle(cmd, CancellationToken.None);

            // Assert (response)
            resp.Should().NotBeNull();
            resp.deviceModel.Should().NotBeNull();
            resp.deviceModel!.DeviceId.Should().Be("dev-002");

            // Assert (DB: same single entity, UpdatedAt bumped)
            var entity = await db.Devices.SingleAsync(d => d.DeviceId == "dev-002");
            entity.UpdatedAt.Should().BeAfter(oldUpdatedAt);
            (await db.Devices.CountAsync(d => d.DeviceId == "dev-002")).Should().Be(1);
        }

        /// <summary>
        /// Handles the when default registered status missing throws invalid operation.
        /// </summary>
        [Fact]
        public async Task Handle_WhenDefaultRegisteredStatusMissing_ThrowsInvalidOperation()
        {
            // Arrange
            await using var db = CreateDbContext(); // note: no DeviceStatuses seeded
            var mapper = ResolveMapper();
            var logger = new Mock<ILogger<RegisterDeviceHandler>>();
            var sut = new RegisterDeviceHandler(db, mapper, logger.Object);

            var cmd = new RegisterDeviceCommand();
            cmd.DeviceId = "dev-003";
            cmd.Model = "ESP32";
            cmd.Owner = "Ops";

            // Act
            var act = async () => await sut.Handle(cmd, CancellationToken.None);

            // Assert
            await act.Should()
                .ThrowAsync<InvalidOperationException>()
                .WithMessage("*Default 'registered' status not found*");
        }
    }

}
