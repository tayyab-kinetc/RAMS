using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("JobTypeName", Name = "UQ__JobTypes__2C951EA8B704DB46", IsUnique = true)]
public partial class JobType
{
    [Key]
    public int JobTypeId { get; set; }

    [StringLength(100)]
    public string JobTypeName { get; set; } = null!;

    [StringLength(500)]
    public string? JobTypeDescription { get; set; }

    public int? DefaultDurationHours { get; set; }

    public bool RequiresApproval { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    [InverseProperty("JobType")]
    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
}
