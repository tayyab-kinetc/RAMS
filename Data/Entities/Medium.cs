using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Entities
{

    [Table("Medium")]
    public class Medium
    {
        [Key]
        public string MedID { get; set; } = string.Empty;


        public string? MedName { get; set; }


        public string? Abbr { get; set; }


        public string? Nature { get; set; }


        public string? Remarks { get; set; }


        public string? Type { get; set; }


        public string? Complanc { get; set; }

        public int? COrder { get; set; }
        public int? BOrder { get; set; }
    }
}