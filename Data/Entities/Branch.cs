using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Entities
{
    [Table("Branch")]
    public class Branch
    {
        [Key]
        public string BID { get; set; }
        public string? BName { get; set; }
        public string? ContP { get; set; }
        public string? Adres { get; set; }
        public string? Ph { get; set; }
        public string? CID { get; set; }
        public string? RID { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public string? Desig { get; set; }
        public string? Type { get; set; }
        public string? PicType { get; set; }
        public string? BPic { get; set; }
        public string? CPh { get; set; }
        public string? Mangr { get; set; }
        public string? ATM { get; set; }
        public string? Batch { get; set; }
        public string? Fax { get; set; }
        public string? Email { get; set; }
        public string? MangOpr { get; set; }
        public string? OMob { get; set; }
        public string? OEmail { get; set; }
        public string? BrnchEmail { get; set; }
        public string? DGMOpr { get; set; }
        public string? DMob { get; set; }
        public string? DPh { get; set; }
        public string? DEmail { get; set; }
        public string? MISInch { get; set; }
        public string? MMob { get; set; }
        public string? MPh { get; set; }
        public string? MEmail { get; set; }
        public string? RCE { get; set; }
        public string? RMob { get; set; }
        public string? RPh { get; set; }
        public string? REmail { get; set; }
        public string? RGMCrdt { get; set; }
        public string? GMob { get; set; }
        public string? GPh { get; set; }
        public string? GEmail { get; set; }
        public string? RMA { get; set; }
        public string? AMob { get; set; }
        public string? APh { get; set; }
        public string? AEmail { get; set; }
        public string? AreaMangr { get; set; }
        public string? NMob { get; set; }
        public string? NPh { get; set; }
        public string? NEmail { get; set; }
        public string? MontrEmail { get; set; }
        public string? Locker { get; set; }
        public string? Comp_id { get; set; }
    }

}
