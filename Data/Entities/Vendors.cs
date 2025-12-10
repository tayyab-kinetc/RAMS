using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Entities
{
    [Table("Vendors")]
    public class Vendors
    {
        [Key]
        public int VendorId { get; set; }

        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? LegalName { get; set; }
        public string? VendorType { get; set; }
        public string? TaxId { get; set; }
        public string? Website { get; set; }

        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? StateProvince { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }

        public string? PrimaryPhone { get; set; }
        public string? PrimaryEmail { get; set; }
        public string? PaymentTerms { get; set; }
        public string? PreferredCurrency { get; set; }

        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? BankRoutingNumber { get; set; }

        public string? VendorStatus { get; set; }
        public int? VendorRating { get; set; }

        public bool? IsPreferredVendor { get; set; }
        public DateTime? InsuranceExpiryDate { get; set; }
        public string? CertificationDetails { get; set; }
        public string? Services { get; set; }
        public string? Notes { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
