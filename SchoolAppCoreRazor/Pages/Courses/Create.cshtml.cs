using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolAppCoreRazor.Models;

namespace SchoolAppCoreRazor.Pages.Courses
{
    public class CreateModel : PageModel
    {
        private readonly SchoolAppCoreRazor.Models.SchoolContext _context;

        public CreateModel(SchoolAppCoreRazor.Models.SchoolContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            PopulateDepartmentsSelectList();
            return Page();
        }

        [BindProperty]
        public Course Course { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                PopulateDepartmentsSelectList(Course.DepartmentID);
                return Page();
            }

            _context.Courses.Add(Course);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
        private void PopulateDepartmentsSelectList(int? selectedDepartment = null)
        {
            if (_context.Departments == null || !_context.Departments.Any())
            {
                ViewData["DepartmentID"] = new SelectList(new List<SelectListItem>(), "Value", "Text");
                return;
            }

            ViewData["DepartmentID"] = new SelectList(
                _context.Departments.Select(d => new
                {
                    d.DepartmentID,
                    DisplayText = $"{d.DepartmentID} - {d.DepartmentName}"
                }),
                "DepartmentID",
                "DisplayText",
                selectedDepartment);
        }
    }
}
