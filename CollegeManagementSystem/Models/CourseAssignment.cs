using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    // This is a join table for the many-to-many relationship
    // between Faculty and Course.
    public class CourseAssignment
    {
        // Composite Primary Key
        public int FacultyID { get; set; }
        public int CourseID { get; set; }

        // Navigation properties
        public Faculty? Faculty { get; set; }
        public Course? Course { get; set; }
    }
}
