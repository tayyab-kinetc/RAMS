using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("InvoiceNumber", Name = "UQ__Invoices__D776E981ED2AAFCF", IsUnique = true)]
public partial class Invoice
{
    [Key]
    public int InvoiceId { get; set; }

    [StringLength(50)]
    public string InvoiceNumber { get; set; } = null!;

    public int ClientId { get; set; }

    public int? JobId { get; set; }

    public DateOnly InvoiceDate { get; set; }

    public DateOnly DueDate { get; set; }

    public DateOnly? PaidDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal SubtotalAmount { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? TaxRate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TaxAmount { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? DiscountRate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DiscountAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal PaidAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal BalanceAmount { get; set; }

    public int StatusId { get; set; }

    [StringLength(50)]
    public string? PaymentMethod { get; set; }

    [StringLength(100)]
    public string? PaymentReference { get; set; }

    [StringLength(10)]
    public string? Currency { get; set; }

    public string? Notes { get; set; }

    public string? Terms { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public bool IsDeleted { get; set; }

    public int? DeletedBy { get; set; }

    public DateTime? DeletedDate { get; set; }

    [ForeignKey("ClientId")]
    [InverseProperty("Invoices")]
    public virtual Client Client { get; set; } = null!;

    [InverseProperty("Invoice")]
    public virtual ICollection<InvoiceLineItem> InvoiceLineItems { get; set; } = new List<InvoiceLineItem>();

    [ForeignKey("JobId")]
    [InverseProperty("Invoices")]
    public virtual Job? Job { get; set; }

    [InverseProperty("Invoice")]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    [ForeignKey("StatusId")]
    [InverseProperty("Invoices")]
    public virtual InvoiceStatus Status { get; set; } = null!;
}
