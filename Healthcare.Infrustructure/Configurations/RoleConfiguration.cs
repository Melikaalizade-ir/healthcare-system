using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(r => r.RoleId);

        builder.Property(r => r.RoleName)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(r => r.RoleName)
            .IsUnique();

        builder.Property(r => r.Description)
            .HasMaxLength(250);
        builder.HasData(
        new Role
        {
            RoleId = 1,
            RoleName = "Patient",
            Description = "Patient user"
        },
        new Role
        {
            RoleId = 2,
            RoleName = "Doctor",
            Description = "Doctor user"
        },
        new Role
        {
            RoleId = 3,
            RoleName = "Pharmacist",
            Description = "Pharmacist user"
        },
        new Role
        {
            RoleId = 4,
            RoleName = "Admin",
            Description = "System administrator"
        }
    );
    }
}
