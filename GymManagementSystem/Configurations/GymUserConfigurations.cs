using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T:GymUser
    {
        public void Configure(EntityTypeBuilder<T> tm)
        {
            tm.Property(g => g.Name).HasColumnType("VarChar").HasMaxLength(50);
            tm.Property(g => g.Phone).HasColumnType("VarChar").HasMaxLength(11);

            tm.HasIndex(g => g.Name).IsUnique();
            tm.HasIndex(g => g.Phone).IsUnique();

            tm.ComplexProperty(g => g.Address);

            tm.ToTable(g =>
            {
                g.HasCheckConstraint("Email_FormartCheck", "Email like '_%@_%._%'");
                g.HasCheckConstraint("Phone_FormartCheck", " Len(Phone)=11 AND (Phone like '010%' or Phone like '012%' or Phone like '011%' or Phone like '015%') ");

            });
        }
    }
}
