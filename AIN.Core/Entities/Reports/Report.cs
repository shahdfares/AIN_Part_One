using AIN.Core.Entities.Categories;
using AIN.Core.Entities.Enums;
using AIN.Core.Entities.Identity;
using AIN.Core.Entities.Locations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Reports
{
    public class Report : BaseAuditableEntity<Guid>
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty ;

        public ReportStatus Status { get; set; } = ReportStatus.Pending;
        public ReportVisibility Visibility { get; set; } = ReportVisibility.Public;

        // Navigation property
        public Guid SubCategoryId { get; set; }
        public virtual SubCategory SubCategory { get; set; } = null!;
        public virtual Ratings? Ratings { get; set; }
        public Guid LocationId { get; set; }
        public virtual Location Location { get; set; } = null!;             // null-forgiving operator
        public  string? UserId { get; set; }
        public required virtual ApplicationUser User { get; set; }

    }
}
