using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories_Contract;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext){_dbContext= dbContext;}


        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct); //Flat Entity
        }

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int Id, DateTime now, CancellationToken ct = default)
        {
            // Member -> MemberShip -> Plan

            return await _dbContext.Members
                 .Include
                (
                    m => m.MemberSubscriptions
                          .Where(ms => ms.EndDate > now) //Active or Upcoming Memberships
                          .OrderBy(ms => ms.StartDate) //Sort by StartDate Ascending
                          .Take(1) // Take the first one (the current or upcoming membership)
                )
                    .ThenInclude(ms => ms.Plan) //All the Plan details of the current or upcoming membership
                    .FirstOrDefaultAsync(m => m.Id == Id, ct); // Find the member by Id



        }
    }
}
