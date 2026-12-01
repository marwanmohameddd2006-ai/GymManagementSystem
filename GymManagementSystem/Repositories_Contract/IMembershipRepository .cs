using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories_Contract
{
    public interface IMembershipRepository
    {
        //Task<IEnumerable<MemberShip>> GetAllPlansAsync(CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
    }
}
