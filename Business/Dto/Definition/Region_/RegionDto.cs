using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Dto.Definition.Region_
{
    public class RegionDto
    {
        public string RegionID { get; set; } = string.Empty;
        public string? RegionName { get; set; }
        public string? CompanyID { get; set; }
        public string? Remarks { get; set; }
    }
    public class CreateRegionDto
    {
        public string RegionID { get; set; } = string.Empty;
        public string? RegionName { get; set; }
        public string? CompanyID { get; set; }
        public string? Remarks { get; set; }
    }
    public class UpdateRegionDto
    {
        public string? RegionName { get; set; }
        public string? CompanyID { get; set; }
        public string? Remarks { get; set; }
    }
    public class RegionD
    {
        public string? RegionName { get; set; }
        public string? CompanyID { get; set; }
        public string? Remarks { get; set; }
    }
}
