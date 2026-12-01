using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories_Contract
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
    }
}
