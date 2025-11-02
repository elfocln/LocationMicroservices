using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CORE.APP.Domain;

namespace Locations.APP.Domain
{
    public class City : Entity
    {
        public string CityName{ get; set; }
        public int CountryId{ get; set; }
        public Country Country { get; set; }
    }
}
