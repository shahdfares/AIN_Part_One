using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Categories
{
    public class SubCategory : BaseEntity<Guid>
    {
        public required string Name { get; set; } 
        public string? Description { get; set; }

        // Navigation Properties
        public Guid? CategoryId { get; set; }
        public virtual Category? Category { get; set; } 
    }
}
