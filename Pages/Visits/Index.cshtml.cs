using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Gym.Web.Data;
using Gym.Web.Models;

namespace Gym.Web.Pages.Visits
{
    public class IndexModel : PageModel
    {
        private readonly Gym.Web.Data.ApplicationDbContext _context;

        public IndexModel(Gym.Web.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Visit> Visit { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Visit = await _context.Visits
                .Include(v => v.Member).ToListAsync();
        }
    }
}
