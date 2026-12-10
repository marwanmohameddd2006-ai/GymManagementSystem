using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories_Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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
        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Add(member);
            return await SaveAllChanges(ct);


        }

        public async Task<Member?> FirstOrDefualt(Expression<Func<Member, bool>> predicate, bool trackChanges = false, CancellationToken ct = default)
        {
            return await
                (
                trackChanges? _dbContext.Members.FirstOrDefaultAsync(predicate, ct)
                :
                _dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct)
                );
        }

        public async Task<int> UpdateMemberAsync(CancellationToken ct = default)
        {
            return await SaveAllChanges(ct);
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member); // State => Deleted
            return await SaveAllChanges(ct);
        }


        private async Task<int> SaveAllChanges(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                Console.WriteLine($"Concurrency exception occurred: {ex.Message}");
                return 0; // Handle concurrency exception, return 0 to indicate failure
            }
        }

    }
}
