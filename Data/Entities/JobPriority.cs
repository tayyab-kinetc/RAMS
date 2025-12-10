using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("PriorityName", Name = "UQ__JobPrior__346EBED66637CC9B", IsUnique = true)]
[Index("PriorityLevel", Name = "UQ__JobPrior__522F13107296E90B", IsUnique = true)]
public partial class JobPriority
{
    [Key]
    public int PriorityId { get; set; }

    [StringLength(50)]
    public string PriorityName { get; set; } = null!;

    public int PriorityLevel { get; set; }

    [StringLength(20)]
    public string? PriorityColor { get; set; }

    [Column("SLAHours")]
    public int? Slahours { get; set; }

    public bool IsActive { get; set; }

    [InverseProperty("Priority")]
    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
}
