using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using razorcrud.Data;
using razorcrud.Models;

namespace razorcrud.Pages.Student
{
    public class DetailsModel : PageModel
    {
        private readonly razorcrud.Data.razorcrudContext _context;

        public DetailsModel(razorcrud.Data.razorcrudContext context)
        {
            _context = context;
        }

        public Stud Stud { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stud = await _context.Stud.FirstOrDefaultAsync(m => m.Id == id);
            if (stud == null)
            {
                return NotFound();
            }
            else
            {
                Stud = stud;
            }
            return Page();
        }
    }
}
