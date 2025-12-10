using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("VendorCode", Name = "UQ__Vendors__10C18F5C4F9F7197", IsUnique = true)]
public partial class Vendor
{
    [Key]
    public int VendorId { get; set; }

    [StringLength(20)]
    public string VendorCode { get; set; } = null!;

    [StringLength(255)]
    public string VendorName { get; set; } = null!;

    [StringLength(255)]
    public string? LegalName { get; set; }

    [StringLength(100)]
    public string? VendorType { get; set; }

    [StringLength(50)]
    public string? TaxId { get; set; }

    [StringLength(255)]
    public string? Website { get; set; }

    [StringLength(255)]
    public string? AddressLine1 { get; set; }

    [StringLength(255)]
    public string? AddressLine2 { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(100)]
    public string? StateProvince { get; set; }

    [StringLength(20)]
    public string? PostalCode { get; set; }

    [StringLength(100)]
    public string? Country { get; set; }

    [StringLength(20)]
    public string? PrimaryPhone { get; set; }

    [StringLength(255)]
    public string? PrimaryEmail { get; set; }

    [StringLength(100)]
    public string? PaymentTerms { get; set; }

    [StringLength(10)]
    public string? PreferredCurrency { get; set; }

    [StringLength(255)]
    public string? BankName { get; set; }

    [StringLength(100)]
    public string? BankAccountNumber { get; set; }

    [StringLength(50)]
    public string? BankRoutingNumber { get; set; }

    [StringLength(50)]
    public string VendorStatus { get; set; } = null!;

    public int? VendorRating { get; set; }

    public bool IsPreferredVendor { get; set; }

    public DateOnly? InsuranceExpiryDate { get; set; }

    [StringLength(1000)]
    public string? CertificationDetails { get; set; }

    public string? Services { get; set; }

    public string? Notes { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public bool IsDeleted { get; set; }

    public int? DeletedBy { get; set; }

    public DateTime? DeletedDate { get; set; }

    [InverseProperty("Vendor")]
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();

    [InverseProperty("Vendor")]
    public virtual ICollection<JobVendor> JobVendors { get; set; } = new List<JobVendor>();

    [InverseProperty("Vendor")]
    public virtual ICollection<VendorContact> VendorContacts { get; set; } = new List<VendorContact>();

    [InverseProperty("Vendor")]
    public virtual ICollection<VendorDocument> VendorDocuments { get; set; } = new List<VendorDocument>();
}
