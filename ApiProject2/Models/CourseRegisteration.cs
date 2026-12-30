namespace ApiProject2.Models
{
    public class CourseRegisteration
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int CourseId { get; set; }

        public virtual User? User { get; set; }
        
        public virtual Course? Course { get; set; }
    }
}
