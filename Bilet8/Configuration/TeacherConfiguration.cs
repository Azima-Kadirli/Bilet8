using Bilet8.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilet8.Configuration;

public class TeacherConfiguration:IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.Property(t => t.Name).IsRequired().HasMaxLength(50);
        builder.HasMany(t => t.Courses).WithOne(c => c.Teacher).HasForeignKey(t => t.TeacherId).HasPrincipalKey(t => t.Id).OnDelete(DeleteBehavior.Cascade);
    }
}