using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RegistryService.Data.Entities;

namespace RegistryService.Data.EntityConfiguration
{
    /// <summary>
    /// Device Configuration
    /// </summary>
    /// <seealso cref="IEntityTypeConfiguration&lt;Device&gt;" />
    public class DeviceConfiguration : IEntityTypeConfiguration<Device>
    {
        /// <summary>
        /// Configures the specified device entity.
        /// </summary>
        /// <param name="deviceEntity">The device entity.</param>
        public void Configure(EntityTypeBuilder<Device> deviceEntity)
        {
            deviceEntity.ToTable("device");
            deviceEntity.HasKey(x => x.Id);
            deviceEntity.HasIndex(x => x.DeviceId).IsUnique();
            deviceEntity.Property(x => x.DeviceId).HasMaxLength(128).IsRequired();
            deviceEntity.Property(x => x.Model).HasMaxLength(128).IsRequired();
            deviceEntity.Property(x => x.Owner).HasMaxLength(128).IsRequired();
            deviceEntity.HasOne(x => x.Status)
                        .WithMany()
                        .HasForeignKey(x => x.StatusId)
                        .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
