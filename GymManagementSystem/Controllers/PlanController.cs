using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories_Contract;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        #region DI
        //Instead of creating Object of Repository,
        //we are asking for the object of IRepository interface. This is called Dependency Injection.
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        { _planRepository = planRepository; _membershipRepository = membershipRepository; }
        #endregion

        #region IndexAction
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllPlansAsync();
            return View(plans);
        }
        #endregion

        #region EditGetAction

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan is null || !plan.IsActive) 
            { TempData["ErrorMessage"] = "Plan Can Not Be Edited Because It Is Not Active OR Not Available"; return RedirectToAction(nameof(Index));  }

            var hasActiveMembership = await _membershipRepository
                                     .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasActiveMembership) 
            { TempData["ErrorMessage"] = "Plan Can Not Be Edited Because It Has Active Memberships"; return RedirectToAction(nameof(Index));  }

            return View(plan);
        }
        #endregion


        #region Temp Data Nots
        //Transfer Extra Infromation from Controller to View
        // But if theere is a redirection [ TempData will live] with its value
        // Stored in Cookie / Session

        //Send success message / Error Message
        // TempData[key]=value
        //Redirect To another request

        //Once is read by View : Data erased [key-value]
        //.Peek () read key-value with removing it -
        //Keep key-value is kept to the next request [once happen key-value erased]
        #endregion
    }
}
