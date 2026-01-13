namespace Simulyasiya2.ViewModels.TeacherVM
{
    public class TeacherUpdateVM
    {
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Rank { get; set; } = string.Empty;
        public IFormFile? ImagePath { get; set; }
        public string CourseName { get; set; } = string.Empty;
    }
}
