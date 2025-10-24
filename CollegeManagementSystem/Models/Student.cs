using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeManagementSystem.Models
{
    public class Student
    {
        public int StudentID { get; set; } // Primary Key

        [Required]
        [StringLength(50)]
        [Display(Name = "Last Name")]
        public string? LastName { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "First name cannot be longer than 50 characters.")]
        [Column("FirstName")]
        [Display(Name = "First Name")]
        public string? FirstMidName { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Enrollment Date")]
        public DateTime EnrollmentDate { get; set; }

        // --- THIS IS THE NEW PROPERTY THAT FIXES THE ERROR ---
        [Display(Name = "Full Name")]
        public string FullName
        {
            get { return FirstMidName + " " + LastName; }
        }

        // Foreign key for Department
        public int DepartmentID { get; set; }

        // Navigation properties
        [ForeignKey("DepartmentID")]
        public virtual Department? Department { get; set; }
        public virtual ICollection<Enrollment>? Enrollments { get; set; }
    }
}

