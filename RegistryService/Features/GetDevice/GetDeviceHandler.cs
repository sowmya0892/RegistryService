using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RegistryService.Data.DBContext;

namespace RegistryService.Features.GetDevice
{
    /// <summary>
    /// Get Device Handler
    /// </summary>
    /// <seealso cref="MediatR.IRequestHandler&lt;RegistryService.Features.GetDevice.GetDeviceCommand, RegistryService.Features.GetDevice.GetDeviceResponse&gt;" />
    public class GetDeviceHandler : IRequestHandler<GetDeviceCommand, GetDeviceResponse?>
    {
        private readonly RegistryDbContext _db;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeviceHandler"/> class.
        /// </summary>
        /// <param name="db">The database.</param>
        /// <param name="mapper">The mapper.</param>
        public GetDeviceHandler(RegistryDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        /// <summary>
        /// Handles the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="ct">The ct.</param>
        /// <returns></returns>
        public async Task<GetDeviceResponse?> Handle(GetDeviceCommand request, CancellationToken ct)
        {
            var entity = await _db.Devices
                .Include(d => d.Status)
                .AsNoTracking()
                .SingleOrDefaultAsync(d => d.DeviceId == request.DeviceId, ct);

            if (entity is null) return null;

            return _mapper.Map<GetDeviceResponse>(entity);
        }
    }
}
