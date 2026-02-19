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
    public class IndexModel : PageModel
    {
        private readonly Gym.Web.Data.ApplicationDbContext _context;

        public IndexModel(Gym.Web.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Plan> Plan { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Plan = await _context.Plans.ToListAsync();
        }
    }
}
