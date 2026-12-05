using GymManagementSystem.ViewModels.PlanViewModel;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Services_Contract
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct= default);
        Task<UpdatePlanViewModel?> GetPlanByIdToUpdateAsync(int id,CancellationToken ct=default);
       
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct=default);

        Task<bool> ToggleActvationAsync(int id, CancellationToken ct=default);
    }
}
