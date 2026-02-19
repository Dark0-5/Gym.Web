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
    public class DetailsModel : PageModel
    {
        private readonly Gym.Web.Data.ApplicationDbContext _context;

        public DetailsModel(Gym.Web.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Visit Visit { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visit = await _context.Visits.FirstOrDefaultAsync(m => m.VisitId == id);

            if (visit is not null)
            {
                Visit = visit;

                return Page();
            }

            return NotFound();
        }
    }
}
