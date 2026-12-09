using GymManagementSystem.Services_Contract;
using GymManagementSystem.ViewModels.MemberViewModel;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        #region Dependency Injection
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService){_memberService = memberService;}
        #endregion


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }


     
        [HttpGet]
        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {
            var memberDetails = await _memberService.GetMemberDetailsWithPlanAsync(id, ct);
            if(memberDetails is null)
            {
                TempData["ErrorMessage"] = $"Member with Id {id} not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberDetails); 
        }


        [HttpGet]
        public IActionResult Create()=> View();

        public async Task<IActionResult> Create(MemberCreateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.CreateMemberAsync(model, ct);

            if (!result)
            {
               ModelState.AddModelError(string.Empty, $"Failed to create member ");
                return View(model);
            }
            TempData["SuccessMessage"] = $"Success Create Member";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            var memberToEdit = await _memberService.GetMemberToEdit(id,ct);
            if (memberToEdit is null)
            {
                TempData["ErrorMessage"] = $"Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberToEdit);
        }





    }


}
