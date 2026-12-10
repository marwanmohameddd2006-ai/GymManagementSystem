using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories_Contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int Id, DateTime now, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);

        Task<int> AddAsync(Member member, CancellationToken ct = default);
        Task<Member?>FirstOrDefualt(Expression<Func<Member, bool>> predicate, bool trackChanges = false, CancellationToken ct = default);
        Task<int> UpdateMemberAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Member member,CancellationToken ct = default);
    }
}
