using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeManagementSystem.Models
{
    public class Subject
    {
        public int SubjectID { get; set; } // Primary Key

        [StringLength(100)]
        public string? Title { get; set; }

        // --- ADD THESE TWO LINES ---
        // Foreign key for Department
        public int DepartmentID { get; set; }

        // Navigation property
        [ForeignKey("DepartmentID")]
        public virtual Department? Department { get; set; }
        // --- END OF ADDITIONS ---

        // Navigation properties
        public virtual ICollection<Course>? Courses { get; set; }
        public virtual ICollection<Exam>? Exams { get; set; }
    }
}

