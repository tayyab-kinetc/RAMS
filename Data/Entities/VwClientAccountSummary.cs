using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Keyless]
public partial class VwClientAccountSummary
{
    public int ClientId { get; set; }

    [StringLength(20)]
    public string ClientCode { get; set; } = null!;

    [StringLength(255)]
    public string ClientName { get; set; } = null!;

    [StringLength(50)]
    public string ClientStatus { get; set; } = null!;

    public int? TotalJobs { get; set; }

    public int? TotalInvoices { get; set; }

    [Column(TypeName = "decimal(38, 2)")]
    public decimal TotalBilled { get; set; }

    [Column(TypeName = "decimal(38, 2)")]
    public decimal TotalPaid { get; set; }

    [Column(TypeName = "decimal(38, 2)")]
    public decimal TotalOutstanding { get; set; }

    public DateOnly? LastInvoiceDate { get; set; }

    public DateTime? LastJobDate { get; set; }
}
