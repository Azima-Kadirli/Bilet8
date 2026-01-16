using System.ComponentModel.DataAnnotations;

namespace Bilet8.ViewModel.Teacher;

public class TeacherUpdateVM
{
    public int Id { get; set; }
    [Required]
    [MaxLength(50)]
    [MinLength(10)]
    public string Name { get; set; }
}