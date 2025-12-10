using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Keyless]
public partial class VwActiveJobsSummary
{
    public int JobId { get; set; }

    [StringLength(50)]
    public string JobNumber { get; set; } = null!;

    [StringLength(255)]
    public string JobTitle { get; set; } = null!;

    [StringLength(255)]
    public string ClientName { get; set; } = null!;

    [StringLength(50)]
    public string StatusName { get; set; } = null!;

    [StringLength(50)]
    public string PriorityName { get; set; } = null!;

    [StringLength(100)]
    public string JobTypeName { get; set; } = null!;

    [StringLength(201)]
    public string? AssignedTo { get; set; }

    public DateTime? DueDate { get; set; }

    public int PercentageComplete { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? EstimatedHours { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? ActualHours { get; set; }

    public int? DaysUntilDue { get; set; }
}
