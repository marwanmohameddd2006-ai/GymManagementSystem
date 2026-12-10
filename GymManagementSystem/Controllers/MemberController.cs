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

        #region GetMemeber&SpcificMember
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
            if (memberDetails is null)
            {
                TempData["ErrorMessage"] = $"Member with Id {id} not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberDetails);
        }
        #endregion

        #region Create

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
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

        #endregion'

        #region Edit

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            var memberToEdit = await _memberService.GetMemberToEdit(id, ct);
            if (memberToEdit is null)
            {
                TempData["ErrorMessage"] = $"Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberToEdit);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, EditMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.UpdateMemberAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError("", $"Failed to update Member");
                return View(model);
            }
            TempData["SuccessMessage"] = $"Success Update Member";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
        {
            var memberToDelete = await _memberService.GetMemberDetailsWithPlanAsync(id, ct);
            if(memberToDelete is null)
            {
                TempData["ErrorMessage"] = $"Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberToDelete);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async  Task<IActionResult> Deleteconfirm([FromRoute] int id, CancellationToken ct)
        {
           var result = await _memberService.DeleteMemberAsync(id, ct);

            if (!result)
                TempData["ErrorMessage"] = $"Failed to delete Member";
            else
                TempData["SuccessMessage"] = $"Success Delete Member";

            return RedirectToAction(nameof(Index));

        }

        #endregion




    }


}
