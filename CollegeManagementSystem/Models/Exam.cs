using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class Exam
    {
        public int ExamID { get; set; } // Primary Key

        [StringLength(50)]
        public string Title { get; set; } // e.g., "Midterm", "Final"

        [Display(Name = "Exam Date")]
        public DateTime ExamDate { get; set; }

        public int MaxScore { get; set; }

        // Foreign key for Course
        public int CourseID { get; set; }

        // Navigation properties
        public Course? Course { get; set; }
        public ICollection<ExamResult>? ExamResults { get; set; }
    }
}
