using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.DTOs.Seeds
{
    public class CategorySeedDto
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
    }
}
