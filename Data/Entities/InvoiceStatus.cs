using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("StatusName", Name = "UQ__InvoiceS__05E7698A1B8286D6", IsUnique = true)]
public partial class InvoiceStatus
{
    [Key]
    public int StatusId { get; set; }

    [StringLength(50)]
    public string StatusName { get; set; } = null!;

    [StringLength(255)]
    public string? StatusDescription { get; set; }

    public bool IsActive { get; set; }

    [InverseProperty("Status")]
    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
