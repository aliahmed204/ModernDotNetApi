using System.ComponentModel.DataAnnotations;

namespace ApiProject2.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }

        public virtual ICollection<CourseRegisteration> Users { get; set; } = new List<CourseRegisteration>();
    }
}
