using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

public partial class DashboardWidget
{
    [Key]
    public int WidgetId { get; set; }

    public int? UserId { get; set; }

    [StringLength(100)]
    public string WidgetName { get; set; } = null!;

    [StringLength(50)]
    public string WidgetType { get; set; } = null!;

    public string? WidgetConfig { get; set; }

    public int Position { get; set; }

    public bool IsVisible { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? ModifiedDate { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("DashboardWidgets")]
    public virtual User? User { get; set; }
}
