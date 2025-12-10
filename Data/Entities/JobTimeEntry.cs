using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

public partial class JobTimeEntry
{
    [Key]
    public int TimeEntryId { get; set; }

    public int JobId { get; set; }

    public int UserId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public int? DurationMinutes { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    public bool IsBillable { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? HourlyRate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TotalAmount { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public bool IsApproved { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? ApprovedDate { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("JobTimeEntryApprovedByNavigations")]
    public virtual User? ApprovedByNavigation { get; set; }

    [ForeignKey("JobId")]
    [InverseProperty("JobTimeEntries")]
    public virtual Job Job { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("JobTimeEntryUsers")]
    public virtual User User { get; set; } = null!;
}
