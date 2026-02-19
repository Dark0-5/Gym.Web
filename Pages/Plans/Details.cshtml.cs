using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Gym.Web.Data;
using Gym.Web.Models;

namespace Gym.Web.Pages.Plans
{
    public class DetailsModel : PageModel
    {
        private readonly Gym.Web.Data.ApplicationDbContext _context;

        public DetailsModel(Gym.Web.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Plan Plan { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var plan = await _context.Plans.FirstOrDefaultAsync(m => m.PlanId == id);

            if (plan is not null)
            {
                Plan = plan;

                return Page();
            }

            return NotFound();
        }
    }
}
