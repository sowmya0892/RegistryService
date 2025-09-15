using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RegistryService.Data.Entities;

namespace RegistryService.Data.EntityConfiguration
{
    /// <summary>
    /// Device Status Configuration
    /// </summary>
    /// <seealso cref="IEntityTypeConfiguration&lt;DeviceStatus&gt;" />
    public class DeviceStatusConfiguration : IEntityTypeConfiguration<DeviceStatus>
    {

        /// <summary>
        /// Configuratuons the specified device status entity.
        /// </summary>
        /// <param name="deviceStatusEntity">The device status entity.</param>
        public void Configure(EntityTypeBuilder<DeviceStatus> deviceStatusEntity)
        {
            deviceStatusEntity.ToTable("device_status");
            deviceStatusEntity.HasKey(x => x.Id);
            deviceStatusEntity.Property(x => x.Code)
                                .HasColumnType("citext")
                                .HasMaxLength(64)
                                .IsRequired();
            deviceStatusEntity.HasIndex(x => x.Code).IsUnique();

            deviceStatusEntity.Property(x => x.Name)
                .HasMaxLength(128)
                .IsRequired();

            deviceStatusEntity.Property(x => x.IsActive)
                .HasDefaultValue(true);

            deviceStatusEntity.Property(x => x.SortOrder)
                .HasDefaultValue(0);

            // DB-side default timestamp (Postgres)
            deviceStatusEntity.Property(x => x.CreatedAt)
                .HasDefaultValueSql("now() at time zone 'utc'");
        }
    }
}
