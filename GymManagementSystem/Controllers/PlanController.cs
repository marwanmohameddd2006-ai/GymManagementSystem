using GymManagementSystem.Entities;
using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories_Contract;
using GymManagementSystem.Services_Contract;
using GymManagementSystem.ViewModels.PlanViewModel;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {

        #region Dependency Injection
        private IPlanService _planService;
        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        #endregion

        #region IndexAction
        public async Task<IActionResult> Index(CancellationToken ct)
        {
          var plans = await _planService.GetAllPlansAsync(ct);

            return View(plans);
        }
        #endregion

        #region EditGetAction

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var planToUpdate = await _planService.GetPlanByIdToUpdateAsync(id, ct);

            if(planToUpdate is null)
            {
                TempData["ErrorMessage"] = "Plan Not Found or Plan has Active Memberships";
                return RedirectToAction(nameof(Index));
            }                       


            return View(planToUpdate);
        }
        #endregion

        #region EditPostAction
        //Action Filter to Prevent CSRF Attack =>  Spcific code run before Spcific Action Method
        //For Post Request Only, Because Get Request is not change the state of the application
        [ValidateAntiForgeryToken] 
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            if(!ModelState.IsValid)
            { return View(UpdatedPlan); }

            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                #region ModelState.[General]
                //This is for ModelState Error Message for EX:DataBase Exception
                //ModelState.AddModelError("", "Plan Update Failed");

                //Handel in View By Using ValidationSummary Tag Helper => <div asp-validation-summary="ModelOnly"></div>
                //this validation summary take model state has (empty key) and display the error message in view 
                #endregion

                TempData["ErrorMessage"] = "Plan Update Failed";
                return View(UpdatedPlan);
            }
        }
        #endregion


        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
         //Soft Delete => Change the Status of the Entity [IsActive] to False No Delete from Database
        {

            var result = await _planService.ToggleActvationAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Plan Status Updated Successfully";
            else
                TempData["ErrorMessage"] = "Plan Status Update Failed";

            return RedirectToAction(nameof(Index));

        }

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
