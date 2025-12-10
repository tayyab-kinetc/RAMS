using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

public partial class ClientDocument
{
    [Key]
    public int DocumentId { get; set; }

    public int ClientId { get; set; }

    [StringLength(255)]
    public string DocumentName { get; set; } = null!;

    [StringLength(50)]
    public string DocumentType { get; set; } = null!;

    [StringLength(255)]
    public string FileName { get; set; } = null!;

    public long? FileSize { get; set; }

    [StringLength(1000)]
    public string? FilePath { get; set; }

    [StringLength(1000)]
    public string? FileUrl { get; set; }

    [StringLength(100)]
    public string? MimeType { get; set; }

    public DateOnly? DocumentDate { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    public bool IsConfidential { get; set; }

    public int? UploadedBy { get; set; }

    public DateTime UploadedDate { get; set; }

    public bool IsDeleted { get; set; }

    public int? DeletedBy { get; set; }

    public DateTime? DeletedDate { get; set; }

    [ForeignKey("ClientId")]
    [InverseProperty("ClientDocuments")]
    public virtual Client Client { get; set; } = null!;

    [ForeignKey("UploadedBy")]
    [InverseProperty("ClientDocuments")]
    public virtual User? UploadedByNavigation { get; set; }
}
