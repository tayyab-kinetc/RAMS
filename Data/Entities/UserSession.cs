using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("RefreshToken", Name = "UQ__UserSess__DEA298DA6A5EC402", IsUnique = true)]
public partial class UserSession
{
    [Key]
    public int SessionId { get; set; }

    public int UserId { get; set; }

    [StringLength(500)]
    public string RefreshToken { get; set; } = null!;

    [StringLength(500)]
    public string? DeviceInfo { get; set; }

    [StringLength(50)]
    public string? IpAddress { get; set; }

    [StringLength(500)]
    public string? UserAgent { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime ExpiryDate { get; set; }

    public DateTime? LastAccessedDate { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UserSessions")]
    public virtual User User { get; set; } = null!;
}
