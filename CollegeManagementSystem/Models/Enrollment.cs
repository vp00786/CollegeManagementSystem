using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeManagementSystem.Models
{
    // This is an enum to store the grade
    public enum Grade
    {
        A, B, C, D, F
    }

    public class Enrollment
    {
        public int EnrollmentID { get; set; } // Primary Key

        // Foreign key for Course
        public int CourseID { get; set; }

        // Foreign key for Student
        public int StudentID { get; set; }

        public Grade? Grade { get; set; } // Nullable enum

        [ForeignKey("CourseID")]
        public virtual Course? Course { get; set; }

        [ForeignKey("StudentID")]
        public virtual Student? Student { get; set; }
    }
}

