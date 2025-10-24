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
    public class CoursesController : Controller
    {
        private readonly SchoolContext _context;

        public CoursesController(SchoolContext context)
        {
            _context = context;
        }

        // GET: Courses
        public async Task<IActionResult> Index()
        {
            var schoolContext = _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Subject)
                .AsNoTracking(); // Added AsNoTracking for efficiency on a read-only list
            return View(await schoolContext.ToListAsync());
        }

        // GET: Courses/Details/5
        // --- THIS METHOD IS UPDATED FOR FACULTY ASSIGNMENT ---
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Fetch the Course, its relationships, and its currently assigned faculty
            var course = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Subject)
                .Include(c => c.Faculty) // Include the CourseAssignment join table
                    .ThenInclude(ca => ca.Faculty) // From the join table, get the Faculty
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.CourseID == id);

            if (course == null)
            {
                return NotFound();
            }

            // --- New Logic to get Faculty for the dropdown ---

            // Get a list of Faculty IDs already assigned to this course
            var assignedFacultyIDs = course.Faculty.Select(ca => ca.FacultyID);

            // Get all faculty from the same department who are NOT already assigned
            var facultyToAssign = await _context.Faculties
                .Where(f => f.DepartmentID == course.DepartmentID && !assignedFacultyIDs.Contains(f.FacultyID))
                .AsNoTracking()
                .ToListAsync();

            ViewData["FacultyToAssign"] = new SelectList(facultyToAssign, "FacultyID", "FullName");

            return View(course);
        }

        // POST: Courses/AssignFaculty
        // --- THIS IS A NEW METHOD ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignFaculty(int courseId, int facultyId)
        {
            // Check if this assignment already exists
            var existingAssignment = await _context.CourseAssignments
                .FirstOrDefaultAsync(ca => ca.CourseID == courseId && ca.FacultyID == facultyId);

            if (existingAssignment == null && facultyId != 0) // facultyId != 0 prevents empty dropdown submission
            {
                var newAssignment = new CourseAssignment
                {
                    CourseID = courseId,
                    FacultyID = facultyId
                };
                _context.CourseAssignments.Add(newAssignment);
                await _context.SaveChangesAsync();
            }

            // Redirect back to the same Details page
            return RedirectToAction(nameof(Details), new { id = courseId });
        }


        // GET: Courses/Create
        public IActionResult Create()
        {
            ViewData["DepartmentID"] = new SelectList(_context.Departments, "DepartmentID", "Name");
            ViewData["SubjectID"] = new SelectList(_context.Subjects, "SubjectID", "Title");
            return View();
        }

        // POST: Courses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CourseID,Title,Credits,DepartmentID,SubjectID")] Course course)
        {
            if (ModelState.IsValid)
            {
                _context.Add(course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartmentID"] = new SelectList(_context.Departments, "DepartmentID", "Name", course.DepartmentID);
            ViewData["SubjectID"] = new SelectList(_context.Subjects, "SubjectID", "Title", course.SubjectID);
            return View(course);
        }

        // GET: Courses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }
            ViewData["DepartmentID"] = new SelectList(_context.Departments, "DepartmentID", "Name", course.DepartmentID);
            ViewData["SubjectID"] = new SelectList(_context.Subjects, "SubjectID", "Title", course.SubjectID);
            return View(course);
        }

        // POST: Courses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CourseID,Title,Credits,DepartmentID,SubjectID")] Course course)
        {
            if (id != course.CourseID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(course);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CourseExists(course.CourseID))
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
            ViewData["DepartmentID"] = new SelectList(_context.Departments, "DepartmentID", "Name", course.DepartmentID);
            ViewData["SubjectID"] = new SelectList(_context.Subjects, "SubjectID", "Title", course.SubjectID);
            return View(course);
        }

        // GET: Courses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Subject)
                .FirstOrDefaultAsync(m => m.CourseID == id);
            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CourseExists(int id)
        {
            return _context.Courses.Any(e => e.CourseID == id);
        }
    }
}

