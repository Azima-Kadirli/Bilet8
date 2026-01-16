using System.ComponentModel.DataAnnotations;

namespace Bilet8.ViewModel.Course;

public class CourseUpdateVM
{
    public int Id {get; set;}
    [Required]
    [MinLength(10)]
    [MaxLength(100)]
    public string Name { get; set; }=string.Empty;
    [Required]
    public IFormFile? Image { get; set; }
    public int ReviewCount  {get; set;}
    public int TeacherId {get; set;}
}