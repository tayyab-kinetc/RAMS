using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("ClientCode", Name = "UQ__Clients__96ADCE1B951DFF17", IsUnique = true)]
[Index("KatalystClientId", Name = "UQ__Clients__DF576D04E5DFF20F", IsUnique = true)]
public partial class Client
{
    [Key]
    public int ClientId { get; set; }

    [StringLength(20)]
    public string ClientCode { get; set; } = null!;

    [StringLength(255)]
    public string ClientName { get; set; } = null!;

    [StringLength(255)]
    public string? LegalName { get; set; }

    [StringLength(100)]
    public string? IndustryType { get; set; }

    [StringLength(50)]
    public string? CompanySize { get; set; }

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

    [StringLength(20)]
    public string? SecondaryPhone { get; set; }

    [StringLength(255)]
    public string? PrimaryEmail { get; set; }

    [StringLength(100)]
    public string? KatalystClientId { get; set; }

    public bool KatalystSyncEnabled { get; set; }

    public DateTime? LastKatalystSyncDate { get; set; }

    [StringLength(50)]
    public string? KatalystSyncStatus { get; set; }

    public int? AccountManagerId { get; set; }

    [StringLength(50)]
    public string ClientStatus { get; set; } = null!;

    public DateOnly? ContractStartDate { get; set; }

    public DateOnly? ContractEndDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CreditLimit { get; set; }

    [StringLength(100)]
    public string? PaymentTerms { get; set; }

    [StringLength(10)]
    public string? PreferredCurrency { get; set; }

    public string? Notes { get; set; }

    [StringLength(500)]
    public string? Tags { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public bool IsDeleted { get; set; }

    public int? DeletedBy { get; set; }

    public DateTime? DeletedDate { get; set; }

    [ForeignKey("AccountManagerId")]
    [InverseProperty("Clients")]
    public virtual User? AccountManager { get; set; }

    [InverseProperty("Client")]
    public virtual ICollection<ClientContact> ClientContacts { get; set; } = new List<ClientContact>();

    [InverseProperty("Client")]
    public virtual ICollection<ClientDocument> ClientDocuments { get; set; } = new List<ClientDocument>();

    [InverseProperty("Client")]
    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    [InverseProperty("Client")]
    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
}
