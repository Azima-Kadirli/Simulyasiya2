using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Simulyasiya2.Models;

namespace Simulyasiya2.Configuration
{
    public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> builder)
        {
            builder.Property(t=>t.Name).IsRequired().HasMaxLength(50);
            builder.Property(t=>t.Surname).IsRequired().HasMaxLength(50);
            builder.Property(t=>t.Rank).IsRequired().HasMaxLength(100);
           
        }
    }
}
