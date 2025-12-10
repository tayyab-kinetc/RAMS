using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Table("AuditLog")]
public partial class AuditLog
{
    [Key]
    public long AuditId { get; set; }

    [StringLength(100)]
    public string TableName { get; set; } = null!;

    public int RecordId { get; set; }

    [StringLength(20)]
    public string ActionType { get; set; } = null!;

    [StringLength(100)]
    public string? ColumnName { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public int? ChangedBy { get; set; }

    public DateTime ChangedDate { get; set; }

    [ForeignKey("ChangedBy")]
    [InverseProperty("AuditLogs")]
    public virtual User? ChangedByNavigation { get; set; }
}
