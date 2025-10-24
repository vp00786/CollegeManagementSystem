using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeManagementSystem.Models
{
    public class Course
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // Let us specify the PK
        public int CourseID { get; set; } // Primary Key

        // --- THIS IS THE MISSING PROPERTY ---
        [StringLength(100)]
        public string? Title { get; set; }
        // ------------------------------------

        public int Credits { get; set; }

        // Foreign key for Department
        public int DepartmentID { get; set; }
        [ForeignKey("DepartmentID")]
        public virtual Department? Department { get; set; }

        // Foreign key for Subject
        public int SubjectID { get; set; }
        [ForeignKey("SubjectID")]
        public virtual Subject? Subject { get; set; }

        // Navigation properties
        public virtual ICollection<Enrollment>? Enrollments { get; set; }
        public virtual ICollection<CourseAssignment>? Faculty { get; set; }
    }
}

