using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RegistryService.Features.GetDevice;
using RegistryService.Features.RegisterDevice;
using RegistryService.Features.UpdateDeviceStatus;
using RegistryService.Models;

namespace RegistryService.Web.Test.Controller
{
    /// <summary>
    /// Devices Controller Test
    /// </summary>
    public class DevicesControllerTests
    {
        /// <summary>
        /// Creates the controller.
        /// </summary>
        /// <param name="mediatorMock">The mediator mock.</param>
        /// <returns></returns>
        private static DevicesController CreateController(Mock<IMediator> mediatorMock)
            => new DevicesController(mediatorMock.Object);

        /// <summary>
        /// Registers the returns created at action with location and body.
        /// </summary>
        [Fact]
        public async Task Register_Returns_CreatedAtAction_With_Location_And_Body()
        {
            // Arrange
            var mediator = new Mock<IMediator>();
            var resp = new RegisterDeviceResponse(new DeviceModel { DeviceId = "dev-123" });
            mediator.Setup(m => m.Send(It.IsAny<RegisterDeviceCommand>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(resp);

            var sut = CreateController(mediator);
            var cmd = new RegisterDeviceCommand();
            cmd.DeviceId = "Device0001";
            cmd.Model = "ERp89";
            cmd.Owner = "XR";

            // Act
            var result = await sut.Register(cmd, CancellationToken.None);

            // Assert
            var created = result as CreatedAtActionResult;
            created.Should().NotBeNull();
            created!.ActionName.Should().Be(nameof(DevicesController.Get));
            created.RouteValues!["deviceId"].Should().Be("dev-123");
            created.Value.Should().Be(resp);

            mediator.Verify(m => m.Send(cmd, It.IsAny<CancellationToken>()), Times.Once);
        }

        /// <summary>
        /// Gets the when found returns ok with device.
        /// </summary>
        [Fact]
        public async Task Get_When_Found_Returns_Ok_With_Device()
        {
            // Arrange
            var mediator = new Mock<IMediator>();
            var model = new GetDeviceResponse(new DeviceModel() { DeviceId = "dev-001" });
            mediator.Setup(m => m.Send(It.Is<GetDeviceCommand>(c => c.DeviceId == "dev-001"), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(model);

            var sut = CreateController(mediator);

            // Act
            var result = await sut.Get("dev-001", CancellationToken.None);

            // Assert
            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().Be(model);
        }

        [Fact]
        public async Task Get_When_NotFound_Returns_NotFound()
        {
            // Arrange
            var mediator = new Mock<IMediator>();
            mediator.Setup(m => m.Send(It.IsAny<GetDeviceCommand>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(() => null);

            var sut = CreateController(mediator);

            // Act
            var result = await sut.Get("missing", CancellationToken.None);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        /// <summary>
        /// Updates the status returns ok with updated device.
        /// </summary>
        [Fact]
        public async Task UpdateStatus_Returns_Ok_With_Updated_Device()
        {
            // Arrange
            var mediator = new Mock<IMediator>();
            var updated = new UpdateDeviceStatusResponse(new DeviceModel { DeviceId = "dev-9" });
            mediator.Setup(m => m.Send(It.IsAny<UpdateDeviceStatusCommand>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(updated);

            var sut = CreateController(mediator);

            // Act
            var result = await sut.UpdateStatus("dev-9", "Enrolled", CancellationToken.None);

            // Assert
            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().Be(updated);
        }

        // ---------- Attribute & Route tests (light reflection checks) ----------

        [Fact]
        public void Controller_Has_Authorize_At_Class_Level()
        {
            var attr = typeof(DevicesController).GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true);
            attr.Should().NotBeNull();
            attr.Should().NotBeEmpty("controller should require authentication by default");
        }

        [Theory]
        [InlineData(nameof(DevicesController.Register), "AdminOnly")]
        [InlineData(nameof(DevicesController.Get), "AdminOnly")]
        [InlineData(nameof(DevicesController.UpdateStatus), "AdminOnly")]
        public void Actions_Have_AdminOnly_Policy(string methodName, string expectedPolicy)
        {
            var method = typeof(DevicesController).GetMethod(methodName)!;
            var authorize = method.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
                                  .Cast<AuthorizeAttribute>()
                                  .ToArray();
            authorize.Should().NotBeEmpty();
            authorize.Any(a => a.Policy == expectedPolicy).Should().BeTrue();
        }

        [Fact]
        public void Routes_Are_Correct()
        {
            var route = typeof(DevicesController).GetCustomAttributes(typeof(RouteAttribute), true)
                                                 .Cast<RouteAttribute>()
                                                 .SingleOrDefault();
            route.Should().NotBeNull();
            route!.Template.Should().Be("api/devices");

            var put = typeof(DevicesController).GetMethod(nameof(DevicesController.UpdateStatus))!
                                               .GetCustomAttributes(typeof(HttpPutAttribute), true)
                                               .Cast<HttpPutAttribute>()
                                               .Single();
            put.Template.Should().Be("{deviceId}/status/{code}");
        }
    }

}
