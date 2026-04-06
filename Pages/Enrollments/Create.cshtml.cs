using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementApp.Models;

namespace SchoolManagementApp.Pages.Enrollments
{
    public class CreateModel : PageModel
    {
        private readonly SchoolManagementApp.Models.SchoolContext _context;

        public CreateModel(SchoolManagementApp.Models.SchoolContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Enrollment Enrollment { get; set; } = default!;

        // Select lists for the view
        public SelectList? CoursesSelectList { get; set; }
        public SelectList? StudentsSelectList { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            await PopulateSelectListsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // ensure dropdown posted actual IDs
            if (Enrollment.CourseID <= 0)
            {
                ModelState.AddModelError(nameof(Enrollment.CourseID), "Please select a course.");
            }

            if (Enrollment.StudentID <= 0)
            {
                ModelState.AddModelError(nameof(Enrollment.StudentID), "Please select a student.");
            }

            // Validate model binding and repopulate lists if showing page again
            if (!ModelState.IsValid)
            {
                await PopulateSelectListsAsync();
                return Page();
            }

            // Prevent duplicate enrollment
            var duplicate = await _context.Enrollments
                .AnyAsync(e => e.StudentID == Enrollment.StudentID && e.CourseID == Enrollment.CourseID);

            if (duplicate)
            {
                ModelState.AddModelError(string.Empty, "This student is already enrolled in the selected course.");
                await PopulateSelectListsAsync();
                return Page();
            }

            try
            {
                _context.Enrollments.Add(Enrollment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError(string.Empty, $"Unable to save changes: {ex.GetBaseException().Message}");
                await PopulateSelectListsAsync();
                return Page();
            }

            return RedirectToPage("./Index");
        }

        private async Task PopulateSelectListsAsync()
        {
            var courses = await _context.Courses
                .OrderBy(c => c.Title)
                .Select(c => new { c.CourseID, c.Title })
                .ToListAsync();

            CoursesSelectList = new SelectList(courses, "CourseID", "Title");

            var students = await _context.Students
                .OrderBy(s => s.LastName)
                .Select(s => new { s.StudentID, FullName = s.LastName + ", " + s.FirstName })
                .ToListAsync();

            StudentsSelectList = new SelectList(students, "StudentID", "FullName");
        }
    }
}