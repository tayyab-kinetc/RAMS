using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

public partial class JobComment
{
    [Key]
    public int CommentId { get; set; }

    public int JobId { get; set; }

    public string CommentText { get; set; } = null!;

    [StringLength(50)]
    public string? CommentType { get; set; }

    public bool IsInternal { get; set; }

    public int? ParentCommentId { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public bool IsDeleted { get; set; }

    public int? DeletedBy { get; set; }

    public DateTime? DeletedDate { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("JobComments")]
    public virtual User CreatedByNavigation { get; set; } = null!;

    [InverseProperty("ParentComment")]
    public virtual ICollection<JobComment> InverseParentComment { get; set; } = new List<JobComment>();

    [ForeignKey("JobId")]
    [InverseProperty("JobComments")]
    public virtual Job Job { get; set; } = null!;

    [ForeignKey("ParentCommentId")]
    [InverseProperty("InverseParentComment")]
    public virtual JobComment? ParentComment { get; set; }
}
