using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("StatusName", Name = "UQ__JobStatu__05E7698A6BFA5CB0", IsUnique = true)]
public partial class JobStatus
{
    [Key]
    public int StatusId { get; set; }

    [StringLength(50)]
    public string StatusName { get; set; } = null!;

    [StringLength(255)]
    public string? StatusDescription { get; set; }

    [StringLength(20)]
    public string? StatusColor { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; }

    public bool IsInitialStatus { get; set; }

    public bool IsFinalStatus { get; set; }

    public DateTime CreatedDate { get; set; }

    [InverseProperty("NewStatus")]
    public virtual ICollection<JobStatusHistory> JobStatusHistoryNewStatuses { get; set; } = new List<JobStatusHistory>();

    [InverseProperty("OldStatus")]
    public virtual ICollection<JobStatusHistory> JobStatusHistoryOldStatuses { get; set; } = new List<JobStatusHistory>();

    [InverseProperty("Status")]
    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
}
