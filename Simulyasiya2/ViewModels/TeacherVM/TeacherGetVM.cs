using Simulyasiya2.Models;

namespace Simulyasiya2.ViewModels.TeacherVM
{
    public class TeacherGetVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Rank { get; set; } = string.Empty;
        public string ImagePath { get; set; }=string.Empty;
        public string CourseName { get; set; } = string.Empty;
    }
}
