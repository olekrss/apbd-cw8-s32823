using apbd_cw8_s32823.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace apbd_cw8_s32823.Configurations;

public class ComponentManufacturerConfiguration : IEntityTypeConfiguration<ComponentManufacturer>
{
    public void Configure(EntityTypeBuilder<ComponentManufacturer> builder)
    {
        builder.ToTable("ComponentManufacturers");
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Abbreviation).HasMaxLength(30).IsRequired();
        builder.Property(e => e.FullName).HasMaxLength(300).IsRequired();
        builder.Property(e => e.FoundationDate).HasColumnType("date").IsRequired();

        builder.HasData(
            new ComponentManufacturer { Id = 1, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = DateTime.Parse("1969-05-01") },
            new ComponentManufacturer { Id = 2, Abbreviation = "NV", FullName = "NVIDIA Corporation", FoundationDate = DateTime.Parse("1993-04-05") },
            new ComponentManufacturer { Id = 3, Abbreviation = "COR", FullName = "Corsair Gaming Inc.", FoundationDate = DateTime.Parse("1994-01-01") }
        );
    }
}