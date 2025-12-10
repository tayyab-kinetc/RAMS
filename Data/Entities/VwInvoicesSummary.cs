using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Keyless]
public partial class VwInvoicesSummary
{
    public int InvoiceId { get; set; }

    [StringLength(50)]
    public string InvoiceNumber { get; set; } = null!;

    public DateOnly InvoiceDate { get; set; }

    public DateOnly DueDate { get; set; }

    [StringLength(255)]
    public string ClientName { get; set; } = null!;

    [StringLength(20)]
    public string ClientCode { get; set; } = null!;

    [StringLength(50)]
    public string InvoiceStatus { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal PaidAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal BalanceAmount { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string PaymentStatus { get; set; } = null!;

    public int? DaysOverdue { get; set; }
}
