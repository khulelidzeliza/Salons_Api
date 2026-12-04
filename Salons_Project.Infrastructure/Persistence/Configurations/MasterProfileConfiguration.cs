using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salons_Project.Domain.Models.Masters;

namespace Salons_Project.Infrastructure.Persistence.Configurations;

public class MasterProfileConfiguration : IEntityTypeConfiguration<MasterProfile>
{
    public void Configure(EntityTypeBuilder<MasterProfile> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Bio).HasMaxLength(2000);
        builder.Property(m => m.InstagramLink).HasMaxLength(255);

        // One profile per user; deleting the user deletes the profile (and its history + portfolio)
        builder.HasOne(m => m.User)
            .WithOne(u => u.MasterProfile)
            .HasForeignKey<MasterProfile>(m => m.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class MasterWorkplaceConfiguration : IEntityTypeConfiguration<MasterWorkPlace>
{
    public void Configure(EntityTypeBuilder<MasterWorkPlace> builder)
    {
        builder.HasKey(w => w.Id);
        builder.Ignore(w => w.IsCurrent);
        builder.Property(w => w.SalonName).IsRequired().HasMaxLength(120);
        builder.Property(w => w.Position).HasMaxLength(120);

        builder.HasOne(w => w.MasterProfile)
            .WithMany(m => m.WorkPlaces)
            .HasForeignKey(w => w.MasterProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        // NoAction: SQL Server refuses a second cascade path (user → salon → workplace).
        // DeleteSalon / DeleteUser clear SalonId first; SalonName keeps the history readable.
        builder.HasOne(w => w.Salon)
            .WithMany(s => s.Team)
            .HasForeignKey(w => w.SalonId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class MasterWorkConfiguration : IEntityTypeConfiguration<MasterWork>
{
    public void Configure(EntityTypeBuilder<MasterWork> builder)
    {
        builder.HasKey(w => w.Id);

        builder.HasOne(w => w.MasterProfile)
            .WithMany(m => m.Works)
            .HasForeignKey(w => w.MasterProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        // Same reason as above
        builder.HasOne(w => w.Salon)
            .WithMany()
            .HasForeignKey(w => w.SalonId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
