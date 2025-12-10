using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Dto.Definition
{
    public class CityDto
    {
        public string CityId { get; set; } = string.Empty;
        public string? CityName { get; set; }
        public string? RegionId { get; set; }
        public string? Remarks { get; set; }
    }

    public class CityCreateDto
    {
        public string CityId { get; set; } = string.Empty;
        public string? CityName { get; set; }
        public string? RegionId { get; set; }
        public string? Remarks { get; set; }
    }
    public class CityUpdateDto
    {
        public string? CityName { get; set; }
        public string? RegionId { get; set; }
        public string? Remarks { get; set; }
    }

}
