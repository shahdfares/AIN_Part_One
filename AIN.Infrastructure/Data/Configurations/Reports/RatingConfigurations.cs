using AIN.Core.Entities.Reports;
using AIN.Infrastructure.Data.Configurations.BaseConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIN.Infrastructure.Data.Configurations.Reports
{
    internal class RatingConfigurations : BaseEntityConfigurations<Ratings, Guid>
    {
        public override void Configure(EntityTypeBuilder<Ratings> builder)
        {
            base.Configure(builder);

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("CK_Review_Rating", "([Rating] >= 1 AND [Rating] <= 5)");
            });


            builder.Property(r => r.CreatedAt).HasDefaultValueSql("SYSDATETIMEOFFSET()");


            builder.HasOne(p => p.User)
                   .WithMany()
                   .HasForeignKey(p => p.UserId);

            // Ensure that the each report has only one rating from the same user 
            builder.HasIndex(r => new { r.ReportId, r.UserId })     
                   .IsUnique();
        }
    }
}
