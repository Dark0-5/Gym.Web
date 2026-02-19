using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Gym.Web.Data;
using Gym.Web.Models;

namespace Gym.Web.Pages.Subscriptions
{
    public class IndexModel : PageModel
    {
        private readonly Gym.Web.Data.ApplicationDbContext _context;

        public IndexModel(Gym.Web.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Subscription> Subscription { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Subscription = await _context.Subscriptions
                .Include(s => s.Member)
                .Include(s => s.Plan).ToListAsync();
        }
    }
}
