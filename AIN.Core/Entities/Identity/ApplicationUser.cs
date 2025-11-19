using AIN.Core.Entities.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public required string DisplayName { get; set; }
        public int TrustPoints { get; set; } = 0;
        public TrustBadge Badge { get; set; } = TrustBadge.Newcomer;
        public string? OtpCode { get; set; }
        public DateTimeOffset? OtpExpiryTime { get; set; } = DateTimeOffset.UtcNow;
        public string? RefreshToken { get; set; }
        public DateTimeOffset? RefreshTokenExpiryTime { get; set; } = DateTimeOffset.UtcNow;
    }
}
