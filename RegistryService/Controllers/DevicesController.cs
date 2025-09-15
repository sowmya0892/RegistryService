using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RegistryService.Features.GetDevice;
using RegistryService.Features.RegisterDevice;
using RegistryService.Features.UpdateDeviceStatus;

/// <summary>
/// Devices Controller
/// </summary>
[ApiController]
[Route("api/devices")]
[Authorize]
public class DevicesController : ControllerBase
{
    /// <summary>
    /// The mediator
    /// </summary>
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="DevicesController"/> class.
    /// </summary>
    /// <param name="mediator">The mediator.</param>
    public DevicesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Registers the specified request.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="ct">The ct.</param>
    /// <returns></returns>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Register([FromBody] RegisterDeviceCommand request, CancellationToken ct)
    {
        var device = await _mediator.Send(request, ct);
        return CreatedAtAction(nameof(Get), new { deviceId = device?.deviceModel?.DeviceId }, device);
    }

    /// <summary>
    /// Gets the specified device identifier.
    /// </summary>
    /// <param name="deviceId">The device identifier.</param>
    /// <param name="ct">The ct.</param>
    /// <returns></returns>
    [HttpGet("{deviceId}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Get(string deviceId, CancellationToken ct)
    {
        var device = await _mediator.Send(new GetDeviceCommand(deviceId), ct);
        return device == null ? NotFound() : Ok(device);
    }

    /// <summary>
    /// Updates the status.
    /// </summary>
    /// <param name="deviceId">The device identifier.</param>
    /// <param name="code">The code.</param>
    /// <param name="ct">The ct.</param>
    /// <returns></returns>
    [HttpPut("{deviceId}/status/{code}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateStatus(string deviceId, string code, CancellationToken ct)
    {
        var device = await _mediator.Send(new UpdateDeviceStatusCommand(deviceId, code), ct);
        return Ok(device);
    }
}
