using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("CreatedDate", Name = "IX_Notifications_CreatedDate")]
[Index("UserId", "IsRead", Name = "IX_Notifications_UserId_IsRead")]
public partial class Notification
{
    [Key]
    public int NotificationId { get; set; }

    public int UserId { get; set; }

    [StringLength(50)]
    public string NotificationType { get; set; } = null!;

    [StringLength(255)]
    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    [StringLength(50)]
    public string? RelatedEntityType { get; set; }

    public int? RelatedEntityId { get; set; }

    public bool IsRead { get; set; }

    public DateTime? ReadDate { get; set; }

    [StringLength(20)]
    public string DeliveryMethod { get; set; } = null!;

    public bool IsSent { get; set; }

    public DateTime? SentDate { get; set; }

    [StringLength(50)]
    public string? DeliveryStatus { get; set; }

    [StringLength(20)]
    public string Priority { get; set; } = null!;

    [StringLength(500)]
    public string? ActionUrl { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public DateTime CreatedDate { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("Notifications")]
    public virtual User User { get; set; } = null!;
}
