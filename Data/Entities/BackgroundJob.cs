using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("Status", "Priority", Name = "IX_BackgroundJobs_Status_Priority")]
public partial class BackgroundJob
{
    [Key]
    public long JobId { get; set; }

    [StringLength(100)]
    public string JobType { get; set; } = null!;

    [StringLength(255)]
    public string? JobName { get; set; }

    public string? JobData { get; set; }

    [StringLength(50)]
    public string Status { get; set; } = null!;

    public int Priority { get; set; }

    public int RetryCount { get; set; }

    public int MaxRetries { get; set; }

    public string? ErrorMessage { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? StartedDate { get; set; }

    public DateTime? CompletedDate { get; set; }

    public DateTime? NextRetryDate { get; set; }
}
