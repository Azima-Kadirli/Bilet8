using Bilet8.Models.Common;

namespace Bilet8.Models;

public class Course:BaseEntity
{
    public string Name { get; set; }=string.Empty;
    public string Image { get; set; }=string.Empty;
    public int ReviewCount  {get; set;}
    public int TeacherId {get; set;}
    public Teacher Teacher { get; set; }
}