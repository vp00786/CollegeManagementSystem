using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    // This table links a Student to an Exam and stores their score
    public class ExamResult
    {
        public int ExamResultID { get; set; } // Primary Key

        // Foreign keys
        public int ExamID { get; set; }
        public int StudentID { get; set; }

        public int Score { get; set; }

        // Navigation properties
        public Exam? Exam { get; set; }
        public Student? Student { get; set; }
    }
}
