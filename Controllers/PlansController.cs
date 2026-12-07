using GymManagement2.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement2.Controllers
{
    public class PlansController(AppDbContext dbContext):Controller
    {
        
        public async Task<IActionResult>Index()
        {
            var plans = await dbContext.Plans.ToListAsync();
            return  View(plans);
        }
        public async Task<IActionResult>Details(int id)
        {
            var plan = await dbContext.Plans.FirstOrDefaultAsync(p => p.Id == 1);
            if(plan == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return  View(plan);
        }
         

    }
}
