using apbd_cw8_s32823.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace apbd_cw8_s32823.Configurations;

public class PCComponentConfiguration : IEntityTypeConfiguration<PCComponent>
{
    public void Configure(EntityTypeBuilder<PCComponent> builder)
    {
        builder.ToTable("PCComponents");
        builder.HasKey(e => new { e.PCId, e.ComponentCode });
        
        builder.Property(e => e.ComponentCode).HasColumnType("char(10)");
        builder.Property(e => e.Amount).IsRequired();

        builder.HasOne(e => e.PC)
            .WithMany(p => p.PCComponents)
            .HasForeignKey(e => e.PCId);

        builder.HasOne(e => e.Component)
            .WithMany(c => c.PCComponents)
            .HasForeignKey(e => e.ComponentCode);

        builder.HasData(
            new PCComponent { PCId = 1, ComponentCode = "CPU0000001", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "GPU0000001", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "RAM0000001", Amount = 2 }
        );
    }
}