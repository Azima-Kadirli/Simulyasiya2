using Simulyasiya2.Models.Common;

namespace Simulyasiya2.Models
{
    public class Course:BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; }
    }
}
