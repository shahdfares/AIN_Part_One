using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities
{
    public abstract class BaseAuditableEntity<TKey> : BaseEntity<TKey>
        where TKey : IEquatable<TKey>
    {
        public required string CreatedOn { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public required string LastModifiedOn { get; set; }
        public DateTimeOffset LastModifiedAt { get; set; } = DateTimeOffset.UtcNow;
       
    }
}
