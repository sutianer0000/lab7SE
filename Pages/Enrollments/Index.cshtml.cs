using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SchoolManagementApp.Models;

namespace SchoolManagementApp.Pages.Enrollments
{
    public class IndexModel : PageModel
    {
        private readonly SchoolContext _context;

        public IndexModel(SchoolContext context)
        {
            _context = context;

            // Optional: set QuestPDF license to Community (safe if not already set)
            try
            {
                QuestPDF.Settings.License = LicenseType.Community;
            }
            catch
            {
                // ignore if already configured
            }
        }

        public IList<Enrollment> Enrollment { get; set; } = default!;

        [BindProperty]
        public int? SelectedCourseId { get; set; }

        public SelectList? CoursesSelectList { get; set; }

        public async Task OnGetAsync()
        {
            Enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .ToListAsync();

            var courses = await _context.Courses
                .OrderBy(c => c.Title)
                .ToListAsync();

            CoursesSelectList = new SelectList(courses, "CourseID", "Title");
        }

        // Generate PDF using QuestPDF
        public async Task<IActionResult> OnPostQuestPdfAsync(string? mode)
        {
            if (!SelectedCourseId.HasValue)
            {
                ModelState.AddModelError(string.Empty, "Please select a course.");
                await OnGetAsync();
                return Page();
            }

            var course = await _context.Courses.FindAsync(SelectedCourseId.Value);

            var students = await _context.Enrollments
                .Where(e => e.CourseID == SelectedCourseId.Value)
                .Include(e => e.Student)
                .Select(e => new
                {
                    StudentID = e.Student.StudentID,
                    FullName = e.Student.LastName + ", " + e.Student.FirstName,
                    EnrollmentDate = e.Student.EnrollmentDate
                })
                .ToListAsync();

            byte[] pdfBytes;
            try
            {
                pdfBytes = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(20);
                        page.DefaultTextStyle(x => x.FontSize(11));

                        page.Header()
                            .Row(row =>
                            {
                                // Updated for QuestPDF 2022.2+ API: use RelativeItem and Column
                                row.RelativeItem().Column(column =>
                                {
                                    column.Item().Text("Student List by Course").FontSize(18).SemiBold();
                                    column.Item().Text($"Course: {(course?.Title ?? SelectedCourseId.Value.ToString())}").FontSize(12);
                                    column.Item().Text($"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC").FontSize(9).FontColor(Colors.Grey.Darken1);
                                });
                            });

                        page.Content().PaddingTop(10).Element(container2 =>
                        {
                            container2.Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(80);
                                    columns.RelativeColumn();
                                    columns.ConstantColumn(100);
                                });

                                // Header
                                table.Header(header =>
                                {
                                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Student ID").SemiBold();
                                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Full Name").SemiBold();
                                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Enrollment Date").SemiBold();
                                });

                                // Rows
                                foreach (var s in students)
                                {
                                    table.Cell().Padding(5).Text(s.StudentID.ToString());
                                    table.Cell().Padding(5).Text(s.FullName);
                                    table.Cell().Padding(5).Text(s.EnrollmentDate.ToString("yyyy-MM-dd"));
                                }
                            });
                        });

                        page.Footer().AlignCenter().Text(text =>
                        {
                            text.CurrentPageNumber();
                            text.Span(" / ");
                            text.TotalPages();
                        });
                    });
                }).GeneratePdf();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"PDF generation failed: {ex.Message}");
                await OnGetAsync();
                return Page();
            }

            var fileName = $"StudentListByCourse_{SelectedCourseId.Value}.pdf";
            var contentType = "application/pdf";
            var disposition = (mode == "download") ? "attachment" : "inline";
            Response.Headers["Content-Disposition"] = $"{disposition}; filename=\"{fileName}\"";

            return File(pdfBytes, contentType);
        }
    }
}