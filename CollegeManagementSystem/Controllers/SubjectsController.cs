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
    public class SubjectsController : Controller
    {
        private readonly SchoolContext _context;

        public SubjectsController(SchoolContext context)
        {
            _context = context;
        }

        // GET: Subjects
        // --- UPDATED TO JOIN DEPARTMENT ---
        public async Task<IActionResult> Index()
        {
            // Join the Department to display its name
            var schoolContext = _context.Subjects.Include(s => s.Department);
            return View(await schoolContext.ToListAsync());
        }

        // GET: Subjects/Details/5
        // --- UPDATED TO JOIN DEPARTMENT ---
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subject = await _context.Subjects
                .Include(s => s.Department) // Join the Department
                .FirstOrDefaultAsync(m => m.SubjectID == id);

            if (subject == null)
            {
                return NotFound();
            }

            return View(subject);
        }

        // GET: Subjects/Create
        // --- UPDATED TO PASS DEPARTMENT LIST ---
        public IActionResult Create()
        {
            // Pass the list of Departments to the view
            ViewData["DepartmentID"] = new SelectList(_context.Departments, "DepartmentID", "Name");
            return View();
        }

        // POST: Subjects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        // --- UPDATED BIND ATTRIBUTE ---
        public async Task<IActionResult> Create([Bind("SubjectID,Title,DepartmentID")] Subject subject)
        {
            if (ModelState.IsValid)
            {
                _context.Add(subject);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // Repopulate the dropdown if the model is invalid
            ViewData["DepartmentID"] = new SelectList(_context.Departments, "DepartmentID", "Name", subject.DepartmentID);
            return View(subject);
        }

        // GET: Subjects/Edit/5
        // --- UPDATED TO PASS DEPARTMENT LIST ---
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null)
            {
                return NotFound();
            }
            ViewData["DepartmentID"] = new SelectList(_context.Departments, "DepartmentID", "Name", subject.DepartmentID);
            return View(subject);
        }

        // POST: Subjects/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        // --- UPDATED BIND ATTRIBUTE ---
        public async Task<IActionResult> Edit(int id, [Bind("SubjectID,Title,DepartmentID")] Subject subject)
        {
            if (id != subject.SubjectID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(subject);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SubjectExists(subject.SubjectID))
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
            ViewData["DepartmentID"] = new SelectList(_context.Departments, "DepartmentID", "Name", subject.DepartmentID);
            return View(subject);
        }

        // GET: Subjects/Delete/5
        // --- UPDATED TO JOIN DEPARTMENT ---
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subject = await _context.Subjects
                .Include(s => s.Department) // Join the Department
                .FirstOrDefaultAsync(m => m.SubjectID == id);

            if (subject == null)
            {
                return NotFound();
            }

            return View(subject);
        }

        // POST: Subjects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject != null)
            {
                _context.Subjects.Remove(subject);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SubjectExists(int id)
        {
            return _context.Subjects.Any(e => e.SubjectID == id);
        }
    }
}
