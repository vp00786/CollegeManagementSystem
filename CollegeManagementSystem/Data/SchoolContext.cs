using CollegeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Data
{
    public class SchoolContext : DbContext
    {
        public SchoolContext(DbContextOptions<SchoolContext> options) : base(options)
        {
        }

        // Add DbSet for each of your models
        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<CourseAssignment> CourseAssignments { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<ExamResult> ExamResults { get; set; }


        // This method is used to manually configure complex relationships
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>()
                .HasOne(d => d.Administrator)
                .WithMany()
                .HasForeignKey("FacultyID") // <-- THIS IS THE FIX
                .OnDelete(DeleteBehavior.Restrict);

            // Configure one-to-many: Department to Faculties
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Faculties)
                .WithOne(f => f.Department)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure one-to-many: Department to Courses
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Courses)
                .WithOne(c => c.Department)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure one-to-many: Department to Students
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Students)
                .WithOne(s => s.Department)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure one-to-many: Course to Enrollments
            modelBuilder.Entity<Course>()
                .HasMany(c => c.Enrollments)
                .WithOne(e => e.Course)
                .OnDelete(DeleteBehavior.Restrict);

            // Composite key for CourseAssignment
            modelBuilder.Entity<CourseAssignment>()
                .HasKey(c => new { c.CourseID, c.FacultyID });

            // Composite key for ExamResult
            modelBuilder.Entity<ExamResult>()
                .HasKey(e => new { e.ExamID, e.StudentID });

            // Composite key for Enrollment
            modelBuilder.Entity<Enrollment>()
                .HasKey(e => new { e.StudentID, e.CourseID });
        }
    }
}

