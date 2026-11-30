using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> s)
        {
            s.Property(s => s.CraetedAt).HasDefaultValueSql("GETDATE()");
            s.ToTable(s =>
            {
                s.HasCheckConstraint("Session_CapacityCheack", "Capacity Between 1 AND 25");
                s.HasCheckConstraint("Session_StartEndCheack", "EndDate>StartDate");

            });

            s.HasOne(s => s.Trainer)
            .WithMany(t => t.Sessions)
            .OnDelete(DeleteBehavior.Restrict); //In DB NoAction
        }
    }
}
