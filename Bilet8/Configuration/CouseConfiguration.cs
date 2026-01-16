using Bilet8.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilet8.Configuration;

public class CouseConfiguration:IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.Property(t => t.Name).IsRequired().HasMaxLength(50);
        builder.Property(t => t.ReviewCount).IsRequired();
        builder.Property(t => t.Image).IsRequired();
        builder.HasOne(t=>t.Teacher).WithMany(c=>c.Courses).HasForeignKey(t => t.TeacherId).HasPrincipalKey(t=>t.Id).OnDelete(DeleteBehavior.Cascade);
    }
}