using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticket9.Models;

namespace Ticket9.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(256);
            builder.Property(x => x.Description).IsRequired().HasMaxLength(512);
            builder.Property(x => x.ImageUrl).IsRequired().HasMaxLength(512);

            builder.HasOne(x => x.Branch).WithMany(x => x.Employees)
                .HasForeignKey(x => x.BranchId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
