namespace RegistryService.Data.Entities
{
    /// <summary>
    /// Device Status
    /// </summary>
    public class DeviceStatus
    {
        public int Id { get; set; }
        public required string Code { get; set; }
        public required string Name { get; set; }
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; } = 0;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public ICollection<Device> Devices { get; set; } = new List<Device>();
    }
}
