using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Table("EmailLog")]
public partial class EmailLog
{
    [Key]
    public int EmailLogId { get; set; }

    [StringLength(255)]
    public string RecipientEmail { get; set; } = null!;

    [StringLength(255)]
    public string? RecipientName { get; set; }

    [StringLength(255)]
    public string? SenderEmail { get; set; }

    [StringLength(255)]
    public string? Subject { get; set; }

    public string? BodyText { get; set; }

    public string? BodyHtml { get; set; }

    [StringLength(50)]
    public string? EmailType { get; set; }

    [StringLength(50)]
    public string Status { get; set; } = null!;

    public DateTime? SentDate { get; set; }

    public string? ErrorMessage { get; set; }

    public int RetryCount { get; set; }

    [StringLength(50)]
    public string? RelatedEntityType { get; set; }

    public int? RelatedEntityId { get; set; }

    public DateTime CreatedDate { get; set; }
}
