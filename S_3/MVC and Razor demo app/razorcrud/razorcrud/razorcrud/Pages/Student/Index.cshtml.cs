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
    public class IndexModel : PageModel
    {
        private readonly razorcrud.Data.razorcrudContext _context;

        public IndexModel(razorcrud.Data.razorcrudContext context)
        {
            _context = context;   
        }

        public IList<Stud> Stud { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Stud = await _context.Stud.ToListAsync();
        }
    }
}
