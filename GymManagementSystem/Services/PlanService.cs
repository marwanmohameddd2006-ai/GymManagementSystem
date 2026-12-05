using GymManagementSystem.Repositories_Contract;
using GymManagementSystem.Services_Contract;
using GymManagementSystem.ViewModels.PlanViewModel;

namespace GymManagementSystem.Services
{
    public class PlanService : IPlanService
    {
        #region DI
        private IPlanRepository _planRepository;
        private IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        { _planRepository = planRepository; _membershipRepository = membershipRepository; } 
        #endregion
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllPlansAsync();
            //Solve the problem of sending Entity to View by using ViewModel
            //Solve Manual Mapping by using AutoMapper
            var plansViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDayes = p.DurationDayes,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return plansViewModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanByIdToUpdateAsync(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdToUpdateAsync(id, ct);

            if (plan is null || !plan.IsActive)
                return null;


           

            if (await HasActiveMembershipAsync(id, ct))
                return null;



            var planToUpdate = new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                PlanDescription = plan.Description,
                PlanDurationDayes = plan.DurationDayes,
                PlanPrice = plan.Price
            };

            return planToUpdate;
        }


        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdToUpdateAsync(id, ct);

            if (plan is null || !plan.IsActive)
                return false;

           

            if (await HasActiveMembershipAsync(id,ct))
                return false;

            plan.Price = UpdatedPlan.PlanPrice;
            plan.DurationDayes = UpdatedPlan.PlanDurationDayes;
            plan.Description = UpdatedPlan.PlanDescription;

            plan.UpdatedAt = DateTime.Now; //Very Important to Update UpdatedAt Property


            var result = await _planRepository.UpdatePlanAsync(ct) > 0;

            return result;
        }

        public async Task<bool> ToggleActvationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdToUpdateAsync(id, ct);

            if (plan is null || (plan.IsActive && await HasActiveMembershipAsync(id, ct)))
                return false;


            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdatePlanAsync(ct) > 0;
            //return true if the update was successful, false otherwise;


        }


        #region Helper Methods
        private async Task<bool> HasActiveMembershipAsync(int planId, CancellationToken ct)
        {
            var hasActiveMembership = await _membershipRepository
                                    .AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);

            return hasActiveMembership;
        } 
        #endregion

    }
}
