using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeManagementSystem.Models
{
    public class Department
    {
        public int DepartmentID { get; set; } // Primary Key

        [StringLength(50, MinimumLength = 3)]
        public string? Name { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        // Foreign key for Administrator (which is a Faculty)
        public int? FacultyID { get; set; }

        [ForeignKey("FacultyID")]
        public virtual Faculty? Administrator { get; set; }

        // Navigation properties for related data

        // Collection of faculties in this department
        public virtual ICollection<Faculty>? Faculties { get; set; }

        // Collection of students in this department
        public virtual ICollection<Student>? Students { get; set; }

        // --- THIS IS THE LINE THAT FIXES THE ERROR ---
        // Collection of courses offered by this department
        public virtual ICollection<Course>? Courses { get; set; }
    }
}

