using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RegistryService.Data.DataSeeder;
using RegistryService.Data.DBContext;
using RegistryService.Data.Entities;


namespace Registry.Repository.Test.DataSeeder
{
    /// <summary>
    /// Data Seed Validation Tests
    /// </summary>
    public class DataSeedValidationTests
    {
        private static RegistryDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<RegistryDbContext>()
                .UseInMemoryDatabase($"seed-val-tests-{Guid.NewGuid()}")
                .Options;
            var ctx = new RegistryDbContext(options);
            ctx.Database.EnsureCreated();
            return ctx;
        }

        /// <summary>
        /// Checks the duplicate device status filters by code existing in database.
        /// </summary>
        [Fact]
        public void CheckDuplicateDeviceStatus_Filters_By_Code_ExistingInDb()
        {
            // Arrange: DB has Registered
            using var db = CreateDb();
            db.DeviceStatuses.Add(new DeviceStatus { Code = "Registered", Name = "Registered" });
            db.SaveChanges();

            var input = new List<DeviceStatus>
        {
            new DeviceStatus { Code = "Registered", Name = "Registered (dup)" }, // should be filtered out
            new DeviceStatus { Code = "Active",     Name = "Active" }            // should remain
        };

            var sut = new DataSeedValidation(db);

            // Act
            var result = sut.CheckDuplicateDeviceStatus(input);

            // Assert
            result.Select(s => s.Code).Should().BeEquivalentTo("Active");
        }

        /// <summary>
        /// Checks the duplicate device status filters by name case insensitive.
        /// </summary>
        [Fact]
        public void CheckDuplicateDeviceStatus_Filters_By_Name_CaseInsensitive()
        {
            // Arrange: DB has "Active" (Name)
            using var db = CreateDb();
            db.DeviceStatuses.Add(new DeviceStatus { Code = "ACT", Name = "Active" });
            db.SaveChanges();

            var input = new List<DeviceStatus>
        {
            new DeviceStatus { Code = "NEW1", Name = "ACTIVE" }, // same name (case-insensitive) => filtered
            new DeviceStatus { Code = "DIS",  Name = "Disabled" } // should remain
        };

            var sut = new DataSeedValidation(db);

            // Act
            var result = sut.CheckDuplicateDeviceStatus(input);

            // Assert
            result.Should().ContainSingle();
            result[0].Code.Should().Be("DIS");
            result[0].Name.Should().Be("Disabled");
        }

        /// <summary>
        /// Checks the duplicate device status returns all new records when not in database.
        /// </summary>
        [Fact]
        public void CheckDuplicateDeviceStatus_Returns_All_New_Records_When_NotInDb()
        {
            // Arrange: DB empty
            using var db = CreateDb();

            var input = new List<DeviceStatus>
        {
            new DeviceStatus { Code = "Active",   Name = "Active" },
            new DeviceStatus { Code = "Disabled", Name = "Disabled" }
        };

            var sut = new DataSeedValidation(db);

            // Act
            var result = sut.CheckDuplicateDeviceStatus(input);

            // Assert
            result.Should().HaveCount(2);
            result.Select(r => r.Code).Should().BeEquivalentTo("Active", "Disabled");
        }

        /// <summary>
        /// Checks the duplicate device status does not deduplicate within input list.
        /// </summary>
        [Fact]
        public void CheckDuplicateDeviceStatus_Does_Not_Deduplicate_Within_Input_List()
        {
            // Arrange: DB empty; method only filters against DB, not within input
            using var db = CreateDb();

            var input = new List<DeviceStatus>
        {
            new DeviceStatus { Code = "Active", Name = "Active" },
            new DeviceStatus { Code = "Active", Name = "Active (dup in input)" }
        };

            var sut = new DataSeedValidation(db);

            // Act
            var result = sut.CheckDuplicateDeviceStatus(input);

            // Assert: both entries remain (documented behavior)
            result.Should().HaveCount(2);
            result.Select(r => r.Code).Should().AllBeEquivalentTo("Active");
        }
    }

}
