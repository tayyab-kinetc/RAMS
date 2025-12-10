using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

public partial class JobVendor
{
    [Key]
    public int JobVendorId { get; set; }

    public int JobId { get; set; }

    public int VendorId { get; set; }

    public DateTime AssignedDate { get; set; }

    public int? AssignedBy { get; set; }

    public DateTime? CompletedDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? VendorCost { get; set; }

    [StringLength(50)]
    public string? PaymentStatus { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    public bool IsActive { get; set; }

    [ForeignKey("AssignedBy")]
    [InverseProperty("JobVendors")]
    public virtual User? AssignedByNavigation { get; set; }

    [ForeignKey("JobId")]
    [InverseProperty("JobVendors")]
    public virtual Job Job { get; set; } = null!;

    [ForeignKey("VendorId")]
    [InverseProperty("JobVendors")]
    public virtual Vendor Vendor { get; set; } = null!;
}
