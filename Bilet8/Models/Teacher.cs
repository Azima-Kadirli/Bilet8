using Bilet8.Models.Common;

namespace Bilet8.Models;

public class Teacher:BaseEntity
{
    public string Name { get; set; }=string.Empty;
    public ICollection<Course> Courses { get; set; }
}