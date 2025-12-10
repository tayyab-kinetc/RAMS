using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

public partial class JobAssignment
{
    [Key]
    public int AssignmentId { get; set; }

    public int JobId { get; set; }

    public int UserId { get; set; }

    [StringLength(100)]
    public string? RoleInJob { get; set; }

    public DateTime AssignedDate { get; set; }

    public int? AssignedBy { get; set; }

    public DateTime? UnassignedDate { get; set; }

    public int? UnassignedBy { get; set; }

    public bool IsActive { get; set; }

    [ForeignKey("AssignedBy")]
    [InverseProperty("JobAssignmentAssignedByNavigations")]
    public virtual User? AssignedByNavigation { get; set; }

    [ForeignKey("JobId")]
    [InverseProperty("JobAssignments")]
    public virtual Job Job { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("JobAssignmentUsers")]
    public virtual User User { get; set; } = null!;
}
