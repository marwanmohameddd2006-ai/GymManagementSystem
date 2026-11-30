using GymManagementSystem.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {

        private GymDbContext dbContext = new GymDbContext(); // Resolved DI

        public async Task<IActionResult>Index()
        {
            var plans = await dbContext.Plans.ToListAsync();
            return View(plans);
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}
