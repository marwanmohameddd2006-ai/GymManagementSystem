using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class MemberConfigurations : GymUserConfigurations<Member>,IEntityTypeConfiguration<Member>
    {
        public new void  Configure(EntityTypeBuilder<Member> m) //Method Hidening
        {
            m.Property(m => m.CraetedAt).HasDefaultValueSql("GETDATE()").HasColumnName("JoinDate");
            base.Configure(m);

        }
    }
}
