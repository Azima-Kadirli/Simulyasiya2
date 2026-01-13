using Simulyasiya2.Models.Common;

namespace Simulyasiya2.Models
{
    public class Teacher:BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Rank { get; set; }
        public string ImagePath { get; set; }
        public ICollection<Course> Courses { get; set; }
    }
}
