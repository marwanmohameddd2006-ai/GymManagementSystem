using GymManagementSystem.Services_Contract;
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

    }
   
    
}
