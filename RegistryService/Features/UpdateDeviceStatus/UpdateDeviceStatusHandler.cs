using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RegistryService.Data.DBContext;
using RegistryService.Models;

namespace RegistryService.Features.UpdateDeviceStatus
{
    /// <summary>
    /// Update Device Status Handler
    /// </summary>
    /// <seealso cref="MediatR.IRequestHandler&lt;RegistryService.Features.UpdateDeviceStatus.UpdateDeviceStatusCommand, RegistryService.Features.UpdateDeviceStatus.UpdateDeviceStatusResponse&gt;" />
    public class UpdateDeviceStatusHandler
     : IRequestHandler<UpdateDeviceStatusCommand, UpdateDeviceStatusResponse>
    {
        private readonly RegistryDbContext _db;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateDeviceStatusHandler> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDeviceStatusHandler"/> class.
        /// </summary>
        /// <param name="db">The database.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        public UpdateDeviceStatusHandler(RegistryDbContext db, IMapper mapper, ILogger<UpdateDeviceStatusHandler> logger)
        {
            _db = db;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Handles the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="ct">The ct.</param>
        /// <returns></returns>
        /// <exception cref="System.Collections.Generic.KeyNotFoundException">Device {request.DeviceId} not found</exception>
        /// <exception cref="System.ArgumentException">Invalid status code: {request.StatusCode}</exception>
        public async Task<UpdateDeviceStatusResponse> Handle(UpdateDeviceStatusCommand request, CancellationToken ct)
        {
            var device = await _db.Devices
                .Include(d => d.Status)
                .SingleOrDefaultAsync(d => d.DeviceId == request.DeviceId, ct);

            if (device is null)
                throw new KeyNotFoundException($"Device {request.DeviceId} not found");

            var newStatus = await _db.DeviceStatuses
                .SingleOrDefaultAsync(s => s.Code == request.StatusCode, ct);

            if (newStatus is null)
                throw new ArgumentException($"Invalid status code: {request.StatusCode}");

            device.StatusId = newStatus.Id;
            device.UpdatedAt = DateTimeOffset.UtcNow;

            await _db.SaveChangesAsync(ct);

            // reload navigation to ensure correct mapping
            await _db.Entry(device).Reference(d => d.Status).LoadAsync(ct);

            _logger.LogInformation("Device {DeviceId} status updated to {StatusCode}",
                device.DeviceId, request.StatusCode);

            return new UpdateDeviceStatusResponse(_mapper.Map<DeviceModel>(device));
        }
    }
}
