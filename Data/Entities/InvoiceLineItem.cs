using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

public partial class InvoiceLineItem
{
    [Key]
    public int LineItemId { get; set; }

    public int InvoiceId { get; set; }

    public int LineNumber { get; set; }

    [StringLength(500)]
    public string Description { get; set; } = null!;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal LineTotal { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? TaxRate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TaxAmount { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? DiscountRate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DiscountAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal NetAmount { get; set; }

    public int? JobId { get; set; }

    [ForeignKey("InvoiceId")]
    [InverseProperty("InvoiceLineItems")]
    public virtual Invoice Invoice { get; set; } = null!;

    [ForeignKey("JobId")]
    [InverseProperty("InvoiceLineItems")]
    public virtual Job? Job { get; set; }
}
