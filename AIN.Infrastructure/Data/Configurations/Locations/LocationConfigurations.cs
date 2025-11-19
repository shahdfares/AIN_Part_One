using AIN.Core.Entities.Locations;
using AIN.Infrastructure.Data.Configurations.BaseConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Infrastructure.Data.Configurations.Locations
{
    internal class LocationConfigurations : BaseEntityConfigurations<Location, Guid>
    {
        public override void Configure(EntityTypeBuilder<Location> builder)
        {
            base.Configure(builder);

            builder.Property(l => l.Town)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(l => l.City)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(l => l.Street)
                   .HasMaxLength(100);
                   

            builder.Property(l => l.Coordinates)
                   .HasColumnType("geography") 
                   .IsRequired();
        }
    }
}
