using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> p)
        {
            p.Property(p => p.CraetedAt).HasDefaultValueSql("GETDATE()");
            p.ToTable(p =>
            {
                p.HasCheckConstraint("Plan_DurationDayesCheack", "DurationDayes Between 1 AND 365");
                
            });

        }
    }
}
