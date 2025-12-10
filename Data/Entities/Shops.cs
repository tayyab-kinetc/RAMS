using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Data.Entities
{
    [Table("Shops")]
    public class Shops
    {
        [Key]
        [StringLength(15)]
        public string? shop_Id { get; set; }

        public string? SybaseID { get; set; }
        public string? Shop_DisplayName { get; set; }
        public string? Shop_OwnerName { get; set; }
        public string? Shop_Phone { get; set; }
        public string? AppName { get; set; }
        public string? Adress { get; set; }
        public string? AppPh { get; set; }
        public string? CNIC { get; set; }
        public string? CID { get; set; }
        public string? RID { get; set; }
        public string? District { get; set; }
        public string? City { get; set; }
        public string? Reg { get; set; }
        public int? Cluster { get; set; }
        public int? SubCluster { get; set; }
        public string? ACMName { get; set; }
        public string? ACMNo { get; set; }
        public string? FranchNo { get; set; }
        public string? Shop_Latitude { get; set; }
        public string? Shop_Longitude { get; set; }
        public string? Shop_ImageName { get; set; }
        public string? ShTypeId { get; set; }
        public string? ClientID { get; set; }
        public bool? IsActive { get; set; }
        public string? Shop_OldID { get; set; }
    }
}
