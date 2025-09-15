using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RegistryService.Constants;
using RegistryService.Data.DBContext;
using RegistryService.Data.Entities;

namespace RegistryService.Features.RegisterDevice
{
    /// <summary>
    /// Register Device Handler
    /// </summary>
    /// <seealso cref="MediatR.IRequestHandler&lt;RegistryService.Features.RegisterDevice.RegisterDeviceCommand, RegistryService.Features.RegisterDevice.RegisterDeviceResponse&gt;" />
    public class RegisterDeviceHandler : IRequestHandler<RegisterDeviceCommand, RegisterDeviceResponse>
    {
        private readonly RegistryDbContext _db;
        private readonly IMapper _mapper;
        private readonly ILogger<RegisterDeviceHandler> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="RegisterDeviceHandler"/> class.
        /// </summary>
        /// <param name="db">The database.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        public RegisterDeviceHandler(RegistryDbContext db, IMapper mapper, ILogger<RegisterDeviceHandler> logger)
        {
            _db = db;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Handles a request
        /// </summary>
        /// <param name="request">The request</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>
        /// Response from the request
        /// </returns>
        /// <exception cref="System.InvalidOperationException">Default 'registered' status not found in DeviceStatuses.</exception>
        public async Task<RegisterDeviceResponse> Handle(RegisterDeviceCommand request, CancellationToken cancellationToken)
        {
            var existing = await _db.Devices
                .Include(d => d.Status)
                .SingleOrDefaultAsync(d => d.DeviceId == request.DeviceId, cancellationToken);

            if (existing is not null)
            {
                existing.UpdatedAt = DateTimeOffset.UtcNow;
                await _db.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Device {DeviceId} re-registered.", existing.DeviceId);

                return _mapper.Map<RegisterDeviceResponse>(existing);
            }

            var status = await _db.DeviceStatuses
                .SingleOrDefaultAsync(s => s.Code == RegistryServiceConstants.DeviceStatus.Registered, cancellationToken);

            if (status is null)
                throw new InvalidOperationException("Default 'registered' status not found in DeviceStatuses.");

            var device = _mapper.Map<Device>(request);
            device.StatusId = status.Id;
            device.RegisteredAt = DateTimeOffset.UtcNow;
            device.UpdatedAt = DateTimeOffset.UtcNow;

            _db.Devices.Add(device);
            await _db.SaveChangesAsync(cancellationToken);
            await _db.Entry(device).Reference(d => d.Status).LoadAsync(cancellationToken);

            _logger.LogInformation("Device {DeviceId} registered successfully.", device.DeviceId);

            return _mapper.Map<RegisterDeviceResponse>(device);
        }
    }

}
