using AIN.Core.DTOs.Seeds;
using AIN.Core.Entities.Categories;
using AIN.Core.RepositoryContract;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AIN.Infrastructure.Data
{
    public class AINContextInitializer(AINDbContext _dbContext) : IAINContextInitializer
    {
       
        public async Task UpdateDatabaseAsync()
        {
            var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();

            if (pendingMigrations.Any())
                await _dbContext.Database.MigrateAsync();       // Update-Database

        }

        public async Task SeedAsync()
        {

            if (_dbContext.Category?.Count() == 0)
            {

                var categoryData = File.ReadAllText("../AIN.Infrastructure/Data/DataSeeds/Category.json");
                var categoriesDto = JsonSerializer.Deserialize<List<CategorySeedDto>>(categoryData);

                if (categoriesDto?.Count() > 0)
                {
                    var categories = categoriesDto.Select(c => new Category
                    {
                        Id = new Guid(),
                        Name = c.Name,
                        Description = c.Description,
                    });

                    foreach (var category in categories)
                    {
                        _dbContext.Set<Category>().Add(category);
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }


            if (_dbContext.SubCategory?.Count() == 0)
            {

                var subCategoryData = File.ReadAllText("../AIN.Infrastructure/Data/DataSeeds/SubCategory.json");
                var subCategoriesDto = JsonSerializer.Deserialize<List<SubCategorySeedDto>>(subCategoryData);

                if (subCategoriesDto?.Count() > 0)
                {
                    var subCategories = subCategoriesDto.Select(c => new SubCategory
                    {
                        Id = new Guid(),
                        Name = c.Name,
                       CategoryId = c.CategoryId
                    });

                    foreach (var subCategory in subCategories)
                    {
                        _dbContext.Set<SubCategory>().Add(subCategory);
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }

        }
    }
}
