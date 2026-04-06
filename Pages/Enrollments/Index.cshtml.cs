using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementApp.Models;

namespace SchoolManagementApp.Pages.Enrollments
{
    public class IndexModel : PageModel
    {
        private readonly SchoolManagementApp.Models.SchoolContext _context;

        public IndexModel(SchoolManagementApp.Models.SchoolContext context)
        {
            _context = context;
        }

        public IList<Enrollment> Enrollment { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Enrollment = await _context.Enrollments.ToListAsync();
        }
    }
}
