using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Enums
{
    public enum ReportStatus
    {

        Pending,
        [EnumMember(Value = "Under Review")]
        UnderReview,
        Dispatched,
        ReSolved,
        Rejected

    }
}
