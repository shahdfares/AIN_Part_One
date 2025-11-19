using AIN.Core.Entities.Categories;
using AIN.Core.Entities.Locations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Infrastructure.Data
{
    public class AINDbContext : DbContext
    {
        public AINDbContext(DbContextOptions<AINDbContext> options)
            : base(options) 
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssemblyInformation).Assembly);

            // Many to Many RelationShip
        }

        #region DbSets

        public DbSet<Category> Category { get; set; }
        public DbSet<SubCategory> SubCategory { get; set; }

        public DbSet<Location> Locations { get; set; }
        #endregion

    }

}
