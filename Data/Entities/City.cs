using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Entities
{
    [Table("City")]
    public class City
    {
        public string CityId { get; set; } = string.Empty; // char(6)    0092
        public string? CityName { get; set; }
        public string? RegionId { get; set; }  // char(6)
        public string? Remarks { get; set; }

       
       
        public List<Region>? Region { get; set; }
    }
}
