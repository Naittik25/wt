using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using razorcrud.Models;

namespace razorcrud.Data
{
    public class razorcrudContext : DbContext
    {
        public razorcrudContext (DbContextOptions<razorcrudContext> options)
            : base(options)
        {
        }

        public DbSet<razorcrud.Models.Stud> Stud { get; set; } = default!;
    }
}
