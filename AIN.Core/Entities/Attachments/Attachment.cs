using AIN.Core.Entities.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Attachments
{
    public class Attachment : BaseEntity<Guid>
    {
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string FileSize { get; set; } = string.Empty;

        // Navigational Property
        public Guid ReportId { get; set; }
        public virtual Report Report { get; set; } = null!;
    }
}
