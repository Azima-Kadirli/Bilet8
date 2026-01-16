namespace Bilet8.ViewModel.Course;

public class CourseGetVM
{
   public int Id { get; set; }
    public string Name { get; set; }=string.Empty;
    public string Image { get; set; }=string.Empty;
    public int ReviewCount  {get; set;}
    public string TeacherName {get; set;}
}