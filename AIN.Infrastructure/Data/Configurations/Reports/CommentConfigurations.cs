using AIN.Core.Entities.Reports;
using AIN.Infrastructure.Data.Configurations.BaseConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Infrastructure.Data.Configurations.Reports
{
    internal class CommentConfigurations : BaseAuditableEntityConfigurations<Comments, Guid>
    {
        public override void Configure(EntityTypeBuilder<Comments> builder)
        {
            base.Configure(builder);

            builder.HasOne(c => c.Report)
                .WithMany()
                .HasForeignKey(c => c.ReportId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

}
