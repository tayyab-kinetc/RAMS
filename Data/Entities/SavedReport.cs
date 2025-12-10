using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

public partial class SavedReport
{
    [Key]
    public int ReportId { get; set; }

    [StringLength(255)]
    public string ReportName { get; set; } = null!;

    [StringLength(100)]
    public string ReportType { get; set; } = null!;

    [StringLength(1000)]
    public string? ReportDescription { get; set; }

    public string? ReportQuery { get; set; }

    public string? ReportParameters { get; set; }

    public int? UserId { get; set; }

    public bool IsPublic { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public DateTime? LastRunDate { get; set; }

    [InverseProperty("Report")]
    public virtual ICollection<ReportSchedule> ReportSchedules { get; set; } = new List<ReportSchedule>();

    [ForeignKey("UserId")]
    [InverseProperty("SavedReports")]
    public virtual User? User { get; set; }
}
