using System.ComponentModel.DataAnnotations;

namespace ApiProject2.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        public virtual ICollection<CourseRegisteration> Courses { get; set; } = new List<CourseRegisteration>();
    }
}