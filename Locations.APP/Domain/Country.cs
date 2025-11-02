using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CORE.APP.Domain;

namespace Locations.APP.Domain
{
    public class Country : Entity
    {
        [Required]
        [StringLength(100)]
        public string CountryName { get; set; }

        public List<City> Cities { get; set; } = new List<City>();
    }
}
