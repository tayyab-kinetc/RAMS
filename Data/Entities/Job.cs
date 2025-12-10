using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("JobNumber", Name = "UQ__Jobs__A6B9B8823D00CFDD", IsUnique = true)]
public partial class Job
{
    [Key]
    public int JobId { get; set; }

    [StringLength(50)]
    public string JobNumber { get; set; } = null!;

    [StringLength(255)]
    public string JobTitle { get; set; } = null!;

    public string? JobDescription { get; set; }

    public int ClientId { get; set; }

    public int JobTypeId { get; set; }

    public int StatusId { get; set; }

    public int PriorityId { get; set; }

    public int? AssignedToUserId { get; set; }

    public int? ProjectManagerId { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime? CompletedDate { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? EstimatedHours { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? ActualHours { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? EstimatedBudget { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ActualCost { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? BillableAmount { get; set; }

    public bool IsBillable { get; set; }

    [StringLength(500)]
    public string? JobLocation { get; set; }

    public string? SpecialRequirements { get; set; }

    [StringLength(500)]
    public string? RequiredSkills { get; set; }

    public int PercentageComplete { get; set; }

    [StringLength(500)]
    public string? Tags { get; set; }

    public string? Notes { get; set; }

    public string? InternalNotes { get; set; }

    public int? CreatedBy { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public bool IsDeleted { get; set; }

    public int? DeletedBy { get; set; }

    public DateTime? DeletedDate { get; set; }

    [ForeignKey("AssignedToUserId")]
    [InverseProperty("JobAssignedToUsers")]
    public virtual User? AssignedToUser { get; set; }

    [ForeignKey("ClientId")]
    [InverseProperty("Jobs")]
    public virtual Client Client { get; set; } = null!;

    [InverseProperty("Job")]
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();

    [InverseProperty("Job")]
    public virtual ICollection<InvoiceLineItem> InvoiceLineItems { get; set; } = new List<InvoiceLineItem>();

    [InverseProperty("Job")]
    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    [InverseProperty("Job")]
    public virtual ICollection<JobAssignment> JobAssignments { get; set; } = new List<JobAssignment>();

    [InverseProperty("Job")]
    public virtual ICollection<JobComment> JobComments { get; set; } = new List<JobComment>();

    [InverseProperty("Job")]
    public virtual ICollection<JobDocument> JobDocuments { get; set; } = new List<JobDocument>();

    [InverseProperty("Job")]
    public virtual ICollection<JobStatusHistory> JobStatusHistories { get; set; } = new List<JobStatusHistory>();

    [InverseProperty("Job")]
    public virtual ICollection<JobTimeEntry> JobTimeEntries { get; set; } = new List<JobTimeEntry>();

    [ForeignKey("JobTypeId")]
    [InverseProperty("Jobs")]
    public virtual JobType JobType { get; set; } = null!;

    [InverseProperty("Job")]
    public virtual ICollection<JobVendor> JobVendors { get; set; } = new List<JobVendor>();

    [ForeignKey("PriorityId")]
    [InverseProperty("Jobs")]
    public virtual JobPriority Priority { get; set; } = null!;

    [ForeignKey("ProjectManagerId")]
    [InverseProperty("JobProjectManagers")]
    public virtual User? ProjectManager { get; set; }

    [ForeignKey("StatusId")]
    [InverseProperty("Jobs")]
    public virtual JobStatus Status { get; set; } = null!;
}
