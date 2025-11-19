using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.RepositoryContract
{
    public interface IAINContextInitializer
    {
        Task UpdateDatabaseAsync();

        Task SeedAsync();
    }
}
