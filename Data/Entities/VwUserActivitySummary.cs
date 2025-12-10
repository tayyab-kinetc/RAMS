using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Keyless]
public partial class VwUserActivitySummary
{
    public int UserId { get; set; }

    [StringLength(50)]
    public string Username { get; set; } = null!;

    [StringLength(201)]
    public string FullName { get; set; } = null!;

    [StringLength(255)]
    public string Email { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime? LastLoginDate { get; set; }

    public int? TotalJobsAssigned { get; set; }

    public int? ActiveJobs { get; set; }

    public int? CompletedJobs { get; set; }
}
