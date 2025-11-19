using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Locations
{
    public class Location : BaseEntity<Guid>
    {
        public string Town { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;

        public Point Coordinates { get; set; } = null!;                // GEOGRAPHY point (Latitude & Longitude)
    }
}
