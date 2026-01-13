using Simulyasiya2.Models;

namespace Simulyasiya2.ViewModels.TeacherVM
{
    public class TeacherCreateVm
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Rank { get; set; }
        public IFormFile ImagePath { get; set; }
    }
}
