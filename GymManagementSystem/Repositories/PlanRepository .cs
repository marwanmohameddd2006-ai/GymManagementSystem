using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories_Contract;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories
{
    public class PlanRepository: IPlanRepository
    {
        #region DI
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext dbContext) { _dbContext = dbContext; }
        #endregion

        #region GetAllPLan
        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
            return plans;

        }
        #endregion

        #region GetPlanById
        public async Task<Plan?> GetPlanByIdToUpdateAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdatePlanAsync(CancellationToken ct = default)
        {

            //Not Use _dbContext.Plans.Update(plan); 
           //This is not required because EF Core is already tracking the entity. So, we don't need to call Update method.
          //No disconnected entity.
            try
            {
                return await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"{ex.Message}");
                return 0; // or throw a custom exception, or handle it as needed
            }


        }
        #endregion


    }
}
