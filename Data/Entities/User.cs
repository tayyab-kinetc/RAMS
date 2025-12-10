using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("Username", Name = "UQ__Users__536C85E42E46B251", IsUnique = true)]
[Index("Email", Name = "UQ__Users__A9D10534E4FBD08C", IsUnique = true)]
public partial class User
{
    [Key]
    public int UserId { get; set; }

    [StringLength(50)]
    public string Username { get; set; } = null!;

    [StringLength(255)]
    public string Email { get; set; } = null!;

    [StringLength(255)]
    public string PasswordHash { get; set; } = null!;

    [StringLength(255)]
    public string PasswordSalt { get; set; } = null!;

    [StringLength(100)]
    public string FirstName { get; set; } = null!;

    [StringLength(100)]
    public string LastName { get; set; } = null!;

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [StringLength(500)]
    public string? ProfileImageUrl { get; set; }

    public bool IsActive { get; set; }

    public bool IsEmailVerified { get; set; }

    [StringLength(255)]
    public string? EmailVerificationToken { get; set; }

    public DateTime? EmailVerificationExpiry { get; set; }

    [StringLength(255)]
    public string? PasswordResetToken { get; set; }

    public DateTime? PasswordResetExpiry { get; set; }

    public DateTime? LastLoginDate { get; set; }

    public DateTime? LastPasswordChangeDate { get; set; }

    public int FailedLoginAttempts { get; set; }

    public DateTime? LockoutEndDate { get; set; }

    public bool TwoFactorEnabled { get; set; }

    [StringLength(255)]
    public string? TwoFactorSecret { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public bool IsDeleted { get; set; }

    public int? DeletedBy { get; set; }

    public DateTime? DeletedDate { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();

    [InverseProperty("ChangedByNavigation")]
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    [InverseProperty("UploadedByNavigation")]
    public virtual ICollection<ClientDocument> ClientDocuments { get; set; } = new List<ClientDocument>();

    [InverseProperty("AccountManager")]
    public virtual ICollection<Client> Clients { get; set; } = new List<Client>();

    [InverseProperty("User")]
    public virtual ICollection<DashboardWidget> DashboardWidgets { get; set; } = new List<DashboardWidget>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<Expense> ExpenseApprovedByNavigations { get; set; } = new List<Expense>();

    [InverseProperty("User")]
    public virtual ICollection<Expense> ExpenseUsers { get; set; } = new List<Expense>();

    [InverseProperty("AssignedToUser")]
    public virtual ICollection<Job> JobAssignedToUsers { get; set; } = new List<Job>();

    [InverseProperty("AssignedByNavigation")]
    public virtual ICollection<JobAssignment> JobAssignmentAssignedByNavigations { get; set; } = new List<JobAssignment>();

    [InverseProperty("User")]
    public virtual ICollection<JobAssignment> JobAssignmentUsers { get; set; } = new List<JobAssignment>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<JobComment> JobComments { get; set; } = new List<JobComment>();

    [InverseProperty("UploadedByNavigation")]
    public virtual ICollection<JobDocument> JobDocuments { get; set; } = new List<JobDocument>();

    [InverseProperty("ProjectManager")]
    public virtual ICollection<Job> JobProjectManagers { get; set; } = new List<Job>();

    [InverseProperty("ChangedByNavigation")]
    public virtual ICollection<JobStatusHistory> JobStatusHistories { get; set; } = new List<JobStatusHistory>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<JobTimeEntry> JobTimeEntryApprovedByNavigations { get; set; } = new List<JobTimeEntry>();

    [InverseProperty("User")]
    public virtual ICollection<JobTimeEntry> JobTimeEntryUsers { get; set; } = new List<JobTimeEntry>();

    [InverseProperty("AssignedByNavigation")]
    public virtual ICollection<JobVendor> JobVendors { get; set; } = new List<JobVendor>();

    [InverseProperty("User")]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    [InverseProperty("ReceivedByNavigation")]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    [InverseProperty("User")]
    public virtual ICollection<SavedReport> SavedReports { get; set; } = new List<SavedReport>();

    [InverseProperty("User")]
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    [InverseProperty("User")]
    public virtual ICollection<UserSession> UserSessions { get; set; } = new List<UserSession>();

    [InverseProperty("UploadedByNavigation")]
    public virtual ICollection<VendorDocument> VendorDocuments { get; set; } = new List<VendorDocument>();
}
