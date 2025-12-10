using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("SettingKey", Name = "UQ__SystemSe__01E719ADDD1E9A8B", IsUnique = true)]
public partial class SystemSetting
{
    [Key]
    public int SettingId { get; set; }

    [StringLength(100)]
    public string SettingKey { get; set; } = null!;

    public string? SettingValue { get; set; }

    [StringLength(50)]
    public string SettingType { get; set; } = null!;

    [StringLength(100)]
    public string? Category { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsEncrypted { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
