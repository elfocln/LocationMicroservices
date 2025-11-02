using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Locations.APP.Domain
{
    public class LocationsDb : DbContext
    {

        public DbSet<Country> Countries { get; set; }
        public DbSet<City>  Cities{ get; set; }
        public LocationsDb(DbContextOptions options) : base(options)
        {

        }

    }
}
