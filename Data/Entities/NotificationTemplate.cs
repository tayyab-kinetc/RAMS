using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("TemplateName", Name = "UQ__Notifica__A6C2DA6697AE76C9", IsUnique = true)]
public partial class NotificationTemplate
{
    [Key]
    public int TemplateId { get; set; }

    [StringLength(100)]
    public string TemplateName { get; set; } = null!;

    [StringLength(50)]
    public string TemplateType { get; set; } = null!;

    [StringLength(255)]
    public string? Subject { get; set; }

    public string BodyTemplate { get; set; } = null!;

    [StringLength(500)]
    public string? Variables { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
