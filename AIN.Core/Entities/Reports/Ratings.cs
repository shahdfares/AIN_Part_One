using AIN.Core.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Reports
{
    public class Ratings : BaseEntity<Guid>
    {
        public int Rating { get; set; } = 1;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        // Navigation Properties
        public Guid ReportId { get; set; }
        public virtual Report Report { get; set; } = null!;
        public required string UserId { get; set; }
        public virtual required ApplicationUser User { get; set; } 


    }
}
