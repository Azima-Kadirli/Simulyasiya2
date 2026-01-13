using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Simulyasiya2.Models;

namespace Simulyasiya2.Configuration
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.Property(c=>c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c=>c.Description).IsRequired().HasMaxLength(255);
            builder.HasOne(c=>c.Teacher).WithMany(c=>c.Courses).HasForeignKey(c=>c.TeacherId).HasPrincipalKey(c=>c.Id).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
