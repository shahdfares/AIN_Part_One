using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.DTOs.Seeds
{
    public class SubCategorySeedDto
    {
        public required string Name { get; set; }
        public Guid? CategoryId { get; set; }
    }
}
