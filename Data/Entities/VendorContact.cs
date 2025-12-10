using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

public partial class VendorContact
{
    [Key]
    public int ContactId { get; set; }

    public int VendorId { get; set; }

    [StringLength(100)]
    public string FirstName { get; set; } = null!;

    [StringLength(100)]
    public string LastName { get; set; } = null!;

    [StringLength(100)]
    public string? JobTitle { get; set; }

    [StringLength(255)]
    public string Email { get; set; } = null!;

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(20)]
    public string? Mobile { get; set; }

    public bool IsPrimaryContact { get; set; }

    public bool IsActive { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? ModifiedDate { get; set; }

    [ForeignKey("VendorId")]
    [InverseProperty("VendorContacts")]
    public virtual Vendor Vendor { get; set; } = null!;
}
