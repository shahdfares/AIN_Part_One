using AIN.Core.Entities.Reports;
using AIN.Infrastructure.Data.Configurations.BaseConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIN.Infrastructure.Data.Configurations.Reports
{
    internal class LikeConfigurations : BaseEntityConfigurations<Likes, Guid>
    {
        public override void Configure(EntityTypeBuilder<Likes> builder)
        {
            base.Configure(builder);

            builder.Property(l => l.CreatedAt).HasDefaultValueSql("SYSDATETIMEOFFSET()");

            builder.HasOne(l => l.Report)
                   .WithMany()
                   .HasForeignKey(l => l.ReportId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(l => l.User)
                   .WithMany()
                   .HasForeignKey(l => l.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Each user cannot like the same report more than once 
            builder.HasIndex(l => new { l.UserId, l.ReportId })
                .IsUnique();
        }
    }
}
