using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Table("JobStatusHistory")]
public partial class JobStatusHistory
{
    [Key]
    public int HistoryId { get; set; }

    public int JobId { get; set; }

    public int? OldStatusId { get; set; }

    public int NewStatusId { get; set; }

    public DateTime StatusChangeDate { get; set; }

    public int ChangedBy { get; set; }

    [StringLength(500)]
    public string? ChangeReason { get; set; }

    [ForeignKey("ChangedBy")]
    [InverseProperty("JobStatusHistories")]
    public virtual User ChangedByNavigation { get; set; } = null!;

    [ForeignKey("JobId")]
    [InverseProperty("JobStatusHistories")]
    public virtual Job Job { get; set; } = null!;

    [ForeignKey("NewStatusId")]
    [InverseProperty("JobStatusHistoryNewStatuses")]
    public virtual JobStatus NewStatus { get; set; } = null!;

    [ForeignKey("OldStatusId")]
    [InverseProperty("JobStatusHistoryOldStatuses")]
    public virtual JobStatus? OldStatus { get; set; }
}
