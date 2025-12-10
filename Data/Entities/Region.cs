using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.Design;
using System.Security.Cryptography;

namespace Data.Entities
{

    [Table("Region")]
    public class Region
    {
        [Key]
        public string RegionID { get; set; } = string.Empty;
        public string? RegionName { get; set; }
        public string? CompanyID { get; set; }
        public string? Remarks { get; set; }

        public City? City { get; set; }
    }
    
  
  
  
    //

}
