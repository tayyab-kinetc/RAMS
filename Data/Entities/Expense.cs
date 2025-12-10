using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("ExpenseNumber", Name = "UQ__Expenses__B0934CAD8ED87F43", IsUnique = true)]
public partial class Expense
{
    [Key]
    public int ExpenseId { get; set; }

    [StringLength(50)]
    public string ExpenseNumber { get; set; } = null!;

    public int? JobId { get; set; }

    public int? VendorId { get; set; }

    public int UserId { get; set; }

    public DateOnly ExpenseDate { get; set; }

    [StringLength(100)]
    public string ExpenseType { get; set; } = null!;

    [StringLength(500)]
    public string Description { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [StringLength(10)]
    public string? Currency { get; set; }

    public bool IsBillable { get; set; }

    public bool IsReimbursable { get; set; }

    [StringLength(255)]
    public string? ReceiptFileName { get; set; }

    [StringLength(1000)]
    public string? ReceiptFilePath { get; set; }

    [StringLength(50)]
    public string ApprovalStatus { get; set; } = null!;

    public int? ApprovedBy { get; set; }

    public DateTime? ApprovedDate { get; set; }

    [StringLength(500)]
    public string? RejectionReason { get; set; }

    [StringLength(50)]
    public string? ReimbursementStatus { get; set; }

    public DateOnly? ReimbursedDate { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public bool IsDeleted { get; set; }

    public int? DeletedBy { get; set; }

    public DateTime? DeletedDate { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("ExpenseApprovedByNavigations")]
    public virtual User? ApprovedByNavigation { get; set; }

    [ForeignKey("JobId")]
    [InverseProperty("Expenses")]
    public virtual Job? Job { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("ExpenseUsers")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("VendorId")]
    [InverseProperty("Expenses")]
    public virtual Vendor? Vendor { get; set; }
}
