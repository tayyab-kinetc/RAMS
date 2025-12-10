using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

public partial class ReportSchedule
{
    [Key]
    public int ScheduleId { get; set; }

    public int ReportId { get; set; }

    [StringLength(255)]
    public string? ScheduleName { get; set; }

    [StringLength(50)]
    public string Frequency { get; set; } = null!;

    public int? DayOfWeek { get; set; }

    public int? DayOfMonth { get; set; }

    public TimeOnly? TimeOfDay { get; set; }

    public string? Recipients { get; set; }

    public bool IsActive { get; set; }

    public DateTime? LastRunDate { get; set; }

    public DateTime? NextRunDate { get; set; }

    public DateTime CreatedDate { get; set; }

    [ForeignKey("ReportId")]
    [InverseProperty("ReportSchedules")]
    public virtual SavedReport Report { get; set; } = null!;
}
