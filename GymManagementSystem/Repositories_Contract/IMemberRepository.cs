using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories_Contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int Id, DateTime now, CancellationToken ct = default);
    }
}
