using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Table("ActivityLog")]
[Index("ActivityDate", Name = "IX_ActivityLog_ActivityDate", AllDescending = true)]
[Index("EntityType", "EntityId", Name = "IX_ActivityLog_EntityType_EntityId")]
[Index("UserId", "ActivityDate", Name = "IX_ActivityLog_UserId_ActivityDate", IsDescending = new[] { false, true })]
public partial class ActivityLog
{
    [Key]
    public long ActivityId { get; set; }

    public int? UserId { get; set; }

    [StringLength(50)]
    public string ActivityType { get; set; } = null!;

    [StringLength(50)]
    public string? EntityType { get; set; }

    public int? EntityId { get; set; }

    [StringLength(500)]
    public string? ActivityDescription { get; set; }

    [StringLength(50)]
    public string? IpAddress { get; set; }

    [StringLength(500)]
    public string? UserAgent { get; set; }

    public string? AdditionalData { get; set; }

    public DateTime ActivityDate { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("ActivityLogs")]
    public virtual User? User { get; set; }
}
