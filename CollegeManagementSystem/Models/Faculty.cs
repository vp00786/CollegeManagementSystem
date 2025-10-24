using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeManagementSystem.Models
{
    public class Faculty
    {
        public int FacultyID { get; set; } // Primary Key

        [StringLength(50)]
        public string? LastName { get; set; }

        [StringLength(50)]
        [Display(Name = "First Name")]
        public string? FirstMidName { get; set; }

        // --- THIS IS THE NEW PROPERTY ---
        [Display(Name = "Full Name")]
        public string FullName
        {
            get { return FirstMidName + " " + LastName; }
        }
        // ---------------------------------

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Hire Date")]
        public DateTime HireDate { get; set; }

        [StringLength(50)]
        public string? OfficeLocation { get; set; }

        // Foreign key for Department
        public int DepartmentID { get; set; }
        [ForeignKey("DepartmentID")]
        public virtual Department? Department { get; set; }

        // Navigation properties
        public virtual ICollection<CourseAssignment>? Courses { get; set; }
    }
}

