using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Gym.Web.Data;
using Gym.Web.Models;

namespace Gym.Web.Pages.Trainers
{
    public class DetailsModel : PageModel
    {
        private readonly Gym.Web.Data.ApplicationDbContext _context;

        public DetailsModel(Gym.Web.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Trainer Trainer { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainer = await _context.Trainers.FirstOrDefaultAsync(m => m.TrainerId == id);

            if (trainer is not null)
            {
                Trainer = trainer;

                return Page();
            }

            return NotFound();
        }
    }
}
