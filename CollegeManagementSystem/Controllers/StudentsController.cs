using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;

namespace CollegeManagementSystem.Controllers
{
    public class StudentsController : Controller
    {
        private readonly SchoolContext _context;

        public StudentsController(SchoolContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> Index()
        {
            var schoolContext = _context.Students.Include(s => s.Department);
            return View(await schoolContext.ToListAsync());
        }

        // GET: Students/Details/5
        // --- THIS METHOD IS NOW MUCH MORE POWERFUL ---
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // This query now joins Student -> Department
            // AND Student -> Enrollments -> Course -> Subject
            var student = await _context.Students
                .Include(s => s.Department)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                        .ThenInclude(c => c.Subject) // Triple Join!
                .AsNoTracking() // Good for read-only pages
                .FirstOrDefaultAsync(m => m.StudentID == id);

            if (student == null)
            {
                return NotFound();
            }

            // --- This is new: Get a list of courses to enroll in ---
            // We get a list of course IDs the student is *already* enrolled in
            var enrolledCourseIDs = student.Enrollments.Select(e => e.CourseID);

            // We fetch all courses whose ID is NOT in the enrolled list
            var coursesToEnroll = await _context.Courses
                .Include(c => c.Subject)
                .Where(c => !enrolledCourseIDs.Contains(c.CourseID))
                .ToListAsync();

            // We pass this list of available courses to the view
            ViewData["CoursesToEnroll"] = new SelectList(coursesToEnroll, "CourseID", "Subject.Title");

            return View(student);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            ViewData["DepartmentID"] = new SelectList(_context.Departments, "DepartmentID", "Name");
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("StudentID,LastName,FirstMidName,EnrollmentDate,DepartmentID")] Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartmentID"] = new SelectList(_context.Departments, "DepartmentID", "Name", student.DepartmentID);
            return View(student);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            ViewData["DepartmentID"] = new SelectList(_context.Departments, "DepartmentID", "Name", student.DepartmentID);
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("StudentID,LastName,FirstMidName,EnrollmentDate,DepartmentID")] Student student)
        {
            if (id != student.StudentID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.StudentID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartmentID"] = new SelectList(_context.Departments, "DepartmentID", "Name", student.DepartmentID);
            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .Include(s => s.Department)
                .FirstOrDefaultAsync(m => m.StudentID == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // --- This is a new method to handle the "Enroll" form ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int studentId, int courseId)
        {
            // Check if the student and course exist
            var studentExists = await _context.Students.AnyAsync(s => s.StudentID == studentId);
            var courseExists = await _context.Courses.AnyAsync(c => c.CourseID == courseId);

            if (studentId == 0 || courseId == 0 || !studentExists || !courseExists)
            {
                // If something is wrong, just redirect back to the student details page
                return RedirectToAction("Details", new { id = studentId });
            }

            // Create the new Enrollment record
            var enrollment = new Enrollment
            {
                StudentID = studentId,
                CourseID = courseId,
                // You could add a Grade property here if you want, e.g., Grade = Grade.A
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            // Send the user back to the details page for the same student
            return RedirectToAction("Details", new { id = studentId });
        }


        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.StudentID == id);
        }
    }
}

