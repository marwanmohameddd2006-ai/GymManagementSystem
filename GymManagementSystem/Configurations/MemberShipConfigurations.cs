using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class MemberShipConfigurations : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> msh)
        {
            msh.HasKey(msh => msh.Id);
            msh.Property(msh => msh.CraetedAt).HasDefaultValueSql("GETDATE()");

            msh.HasOne(msh => msh.Plan)
                .WithMany(p => p.PlanSubscriptions)
                .HasForeignKey(msh => msh.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            msh.HasOne(msh => msh.Member)
                .WithMany(m => m.MemberSubscriptions)
                .HasForeignKey(msh => msh.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            msh.Ignore(msh => msh.Status);  

        }
    }
}
