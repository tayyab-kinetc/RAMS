using Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using static System.Formats.Asn1.AsnWriter;

namespace Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ActivityLog> ActivityLogs { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<BackgroundJob> BackgroundJobs { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<ClientContact> ClientContacts { get; set; }

    public virtual DbSet<ClientDocument> ClientDocuments { get; set; }

    public virtual DbSet<DashboardWidget> DashboardWidgets { get; set; }

    public virtual DbSet<EmailLog> EmailLogs { get; set; }

    public virtual DbSet<Expense> Expenses { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<InvoiceLineItem> InvoiceLineItems { get; set; }

    public virtual DbSet<InvoiceStatus> InvoiceStatuses { get; set; }

    public virtual DbSet<Job> Jobs { get; set; }

    public virtual DbSet<JobAssignment> JobAssignments { get; set; }

    public virtual DbSet<JobComment> JobComments { get; set; }

    public virtual DbSet<JobDocument> JobDocuments { get; set; }

    public virtual DbSet<JobPriority> JobPriorities { get; set; }

    public virtual DbSet<JobStatus> JobStatuses { get; set; }

    public virtual DbSet<JobStatusHistory> JobStatusHistories { get; set; }

    public virtual DbSet<JobTimeEntry> JobTimeEntries { get; set; }

    public virtual DbSet<JobType> JobTypes { get; set; }

    public virtual DbSet<JobVendor> JobVendors { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<NotificationTemplate> NotificationTemplates { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<ReportSchedule> ReportSchedules { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<SavedReport> SavedReports { get; set; }

    public virtual DbSet<SystemSetting> SystemSettings { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<UserSession> UserSessions { get; set; }

    public virtual DbSet<Vendor> Vendors { get; set; }

    public virtual DbSet<VendorContact> VendorContacts { get; set; }

    public virtual DbSet<VendorDocument> VendorDocuments { get; set; }

    public virtual DbSet<VwActiveJobsSummary> VwActiveJobsSummaries { get; set; }

    public virtual DbSet<VwClientAccountSummary> VwClientAccountSummaries { get; set; }

    public virtual DbSet<VwInvoicesSummary> VwInvoicesSummaries { get; set; }

    public virtual DbSet<VwUserActivitySummary> VwUserActivitySummaries { get; set; }
    public virtual DbSet<Region> Regions { get; set; }
    public virtual DbSet<City> Citys { get; set; }
    public virtual DbSet<Medium> Mediums { get; set; }
    public virtual DbSet<Branch> Branchs { get; set; }
    public virtual DbSet<Shops> Shop { get; set; }
    public virtual DbSet<Vendors> Vendor { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=192.168.4.54;Database=KineticRAMS;User ID=sa;Password=testing@2024;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.HasKey(e => e.ActivityId).HasName("PK__Activity__45F4A79159AEFA2E");

            entity.Property(e => e.ActivityDate).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.User).WithMany(p => p.ActivityLogs).HasConstraintName("FK_ActivityLog_Users");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.AuditId).HasName("PK__AuditLog__A17F2398D1A4AFC5");

            entity.Property(e => e.ChangedDate).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.ChangedByNavigation).WithMany(p => p.AuditLogs).HasConstraintName("FK_AuditLog_ChangedBy");
        });

        modelBuilder.Entity<BackgroundJob>(entity =>
        {
            entity.HasKey(e => e.JobId).HasName("PK__Backgrou__056690C2B59FCF56");

            entity.HasIndex(e => e.NextRetryDate, "IX_BackgroundJobs_NextRetryDate").HasFilter("([Status]='Failed')");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.MaxRetries).HasDefaultValue(3);
            entity.Property(e => e.Priority).HasDefaultValue(5);
            entity.Property(e => e.Status).HasDefaultValue("Pending");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("PK__Clients__E67E1A249059F0F5");

            entity.HasIndex(e => e.AccountManagerId, "IX_Clients_AccountManagerId").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.ClientCode, "IX_Clients_ClientCode").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.ClientStatus, "IX_Clients_ClientStatus").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.KatalystClientId, "IX_Clients_KatalystClientId").HasFilter("([KatalystClientId] IS NOT NULL)");

            entity.Property(e => e.ClientStatus).HasDefaultValue("Active");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.PreferredCurrency).HasDefaultValue("USD");

            entity.HasOne(d => d.AccountManager).WithMany(p => p.Clients).HasConstraintName("FK_Clients_AccountManager");
        });

        modelBuilder.Entity<ClientContact>(entity =>
        {
            entity.HasKey(e => e.ContactId).HasName("PK__ClientCo__5C66259B9A3D177D");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Client).WithMany(p => p.ClientContacts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClientContacts_Clients");
        });

        modelBuilder.Entity<ClientDocument>(entity =>
        {
            entity.HasKey(e => e.DocumentId).HasName("PK__ClientDo__1ABEEF0FC6B2FD80");

            entity.Property(e => e.UploadedDate).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Client).WithMany(p => p.ClientDocuments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClientDocuments_Clients");

            entity.HasOne(d => d.UploadedByNavigation).WithMany(p => p.ClientDocuments).HasConstraintName("FK_ClientDocuments_UploadedBy");
        });

        modelBuilder.Entity<DashboardWidget>(entity =>
        {
            entity.HasKey(e => e.WidgetId).HasName("PK__Dashboar__ADFD3012A626D1A9");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsVisible).HasDefaultValue(true);

            entity.HasOne(d => d.User).WithMany(p => p.DashboardWidgets).HasConstraintName("FK_DashboardWidgets_Users");
        });

        modelBuilder.Entity<EmailLog>(entity =>
        {
            entity.HasKey(e => e.EmailLogId).HasName("PK__EmailLog__E8CB41CCB5A7248B");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Status).HasDefaultValue("Pending");
        });

        modelBuilder.Entity<Expense>(entity =>
        {
            entity.HasKey(e => e.ExpenseId).HasName("PK__Expenses__1445CFD3A065FFE1");

            entity.Property(e => e.ApprovalStatus).HasDefaultValue("Pending");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Currency).HasDefaultValue("USD");
            entity.Property(e => e.IsReimbursable).HasDefaultValue(true);
            entity.Property(e => e.ReimbursementStatus).HasDefaultValue("Pending");

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ExpenseApprovedByNavigations).HasConstraintName("FK_Expenses_ApprovedBy");

            entity.HasOne(d => d.Job).WithMany(p => p.Expenses).HasConstraintName("FK_Expenses_Jobs");

            entity.HasOne(d => d.User).WithMany(p => p.ExpenseUsers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Expenses_Users");

            entity.HasOne(d => d.Vendor).WithMany(p => p.Expenses).HasConstraintName("FK_Expenses_Vendors");
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceId).HasName("PK__Invoices__D796AAB5A6FE219F");

            entity.HasIndex(e => e.ClientId, "IX_Invoices_ClientId").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.DueDate, "IX_Invoices_DueDate").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.InvoiceDate, "IX_Invoices_InvoiceDate").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.InvoiceNumber, "IX_Invoices_InvoiceNumber").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.StatusId, "IX_Invoices_StatusId").HasFilter("([IsDeleted]=(0))");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Currency).HasDefaultValue("USD");
            entity.Property(e => e.DiscountRate).HasDefaultValue(0m);
            entity.Property(e => e.TaxRate).HasDefaultValue(0m);

            entity.HasOne(d => d.Client).WithMany(p => p.Invoices)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Invoices_Clients");

            entity.HasOne(d => d.Job).WithMany(p => p.Invoices).HasConstraintName("FK_Invoices_Jobs");

            entity.HasOne(d => d.Status).WithMany(p => p.Invoices)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Invoices_InvoiceStatuses");
        });

        modelBuilder.Entity<InvoiceLineItem>(entity =>
        {
            entity.HasKey(e => e.LineItemId).HasName("PK__InvoiceL__8A871B8E8C686D8E");

            entity.Property(e => e.DiscountRate).HasDefaultValue(0m);
            entity.Property(e => e.Quantity).HasDefaultValue(1m);
            entity.Property(e => e.TaxRate).HasDefaultValue(0m);

            entity.HasOne(d => d.Invoice).WithMany(p => p.InvoiceLineItems).HasConstraintName("FK_InvoiceLineItems_Invoices");

            entity.HasOne(d => d.Job).WithMany(p => p.InvoiceLineItems).HasConstraintName("FK_InvoiceLineItems_Jobs");
        });

        modelBuilder.Entity<InvoiceStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("PK__InvoiceS__C8EE2063F6D64125");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasKey(e => e.JobId).HasName("PK__Jobs__056690C22C74AEA3");

            entity.HasIndex(e => e.AssignedToUserId, "IX_Jobs_AssignedToUserId").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.ClientId, "IX_Jobs_ClientId").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.CreatedDate, "IX_Jobs_CreatedDate").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.DueDate, "IX_Jobs_DueDate").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.JobNumber, "IX_Jobs_JobNumber").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.ProjectManagerId, "IX_Jobs_ProjectManagerId").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.StatusId, "IX_Jobs_StatusId").HasFilter("([IsDeleted]=(0))");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsBillable).HasDefaultValue(true);

            entity.HasOne(d => d.AssignedToUser).WithMany(p => p.JobAssignedToUsers).HasConstraintName("FK_Jobs_AssignedTo");

            entity.HasOne(d => d.Client).WithMany(p => p.Jobs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Jobs_Clients");

            entity.HasOne(d => d.JobType).WithMany(p => p.Jobs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Jobs_JobTypes");

            entity.HasOne(d => d.Priority).WithMany(p => p.Jobs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Jobs_JobPriorities");

            entity.HasOne(d => d.ProjectManager).WithMany(p => p.JobProjectManagers).HasConstraintName("FK_Jobs_ProjectManager");

            entity.HasOne(d => d.Status).WithMany(p => p.Jobs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Jobs_JobStatuses");
        });

        modelBuilder.Entity<JobAssignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId).HasName("PK__JobAssig__32499E77E288A4C6");

            entity.Property(e => e.AssignedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AssignedByNavigation).WithMany(p => p.JobAssignmentAssignedByNavigations).HasConstraintName("FK_JobAssignments_AssignedBy");

            entity.HasOne(d => d.Job).WithMany(p => p.JobAssignments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobAssignments_Jobs");

            entity.HasOne(d => d.User).WithMany(p => p.JobAssignmentUsers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobAssignments_Users");
        });

        modelBuilder.Entity<JobComment>(entity =>
        {
            entity.HasKey(e => e.CommentId).HasName("PK__JobComme__C3B4DFCA1624847C");

            entity.Property(e => e.CommentType).HasDefaultValue("General");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.JobComments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobComments_CreatedBy");

            entity.HasOne(d => d.Job).WithMany(p => p.JobComments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobComments_Jobs");

            entity.HasOne(d => d.ParentComment).WithMany(p => p.InverseParentComment).HasConstraintName("FK_JobComments_ParentComment");
        });

        modelBuilder.Entity<JobDocument>(entity =>
        {
            entity.HasKey(e => e.DocumentId).HasName("PK__JobDocum__1ABEEF0FD53A2E36");

            entity.Property(e => e.UploadedDate).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Job).WithMany(p => p.JobDocuments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobDocuments_Jobs");

            entity.HasOne(d => d.UploadedByNavigation).WithMany(p => p.JobDocuments).HasConstraintName("FK_JobDocuments_UploadedBy");
        });

        modelBuilder.Entity<JobPriority>(entity =>
        {
            entity.HasKey(e => e.PriorityId).HasName("PK__JobPrior__D0A3D0BE0CE0DD2A");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<JobStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("PK__JobStatu__C8EE2063B3299031");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<JobStatusHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PK__JobStatu__4D7B4ABDE8011519");

            entity.Property(e => e.StatusChangeDate).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.ChangedByNavigation).WithMany(p => p.JobStatusHistories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobStatusHistory_ChangedBy");

            entity.HasOne(d => d.Job).WithMany(p => p.JobStatusHistories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobStatusHistory_Jobs");

            entity.HasOne(d => d.NewStatus).WithMany(p => p.JobStatusHistoryNewStatuses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobStatusHistory_NewStatus");

            entity.HasOne(d => d.OldStatus).WithMany(p => p.JobStatusHistoryOldStatuses).HasConstraintName("FK_JobStatusHistory_OldStatus");
        });

        modelBuilder.Entity<JobTimeEntry>(entity =>
        {
            entity.HasKey(e => e.TimeEntryId).HasName("PK__JobTimeE__36FCE7C99328874F");

            entity.ToTable(tb => tb.HasTrigger("trg_CalculateTimeEntryTotal"));

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsBillable).HasDefaultValue(true);

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.JobTimeEntryApprovedByNavigations).HasConstraintName("FK_JobTimeEntries_ApprovedBy");

            entity.HasOne(d => d.Job).WithMany(p => p.JobTimeEntries)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobTimeEntries_Jobs");

            entity.HasOne(d => d.User).WithMany(p => p.JobTimeEntryUsers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobTimeEntries_Users");
        });

        modelBuilder.Entity<JobType>(entity =>
        {
            entity.HasKey(e => e.JobTypeId).HasName("PK__JobTypes__E1F462AD4C83E02E");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<JobVendor>(entity =>
        {
            entity.HasKey(e => e.JobVendorId).HasName("PK__JobVendo__F95416AB975451F1");

            entity.Property(e => e.AssignedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PaymentStatus).HasDefaultValue("Pending");

            entity.HasOne(d => d.AssignedByNavigation).WithMany(p => p.JobVendors).HasConstraintName("FK_JobVendors_AssignedBy");

            entity.HasOne(d => d.Job).WithMany(p => p.JobVendors)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobVendors_Jobs");

            entity.HasOne(d => d.Vendor).WithMany(p => p.JobVendors)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobVendors_Vendors");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PK__Notifica__20CF2E126E29B132");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.DeliveryMethod).HasDefaultValue("InApp");
            entity.Property(e => e.Priority).HasDefaultValue("Normal");

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notifications_Users");
        });

        modelBuilder.Entity<NotificationTemplate>(entity =>
        {
            entity.HasKey(e => e.TemplateId).HasName("PK__Notifica__F87ADD277338A3C5");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payments__9B556A38F12C62AB");

            entity.ToTable(tb => tb.HasTrigger("trg_UpdateInvoiceBalance"));

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Invoice).WithMany(p => p.Payments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_Invoices");

            entity.HasOne(d => d.ReceivedByNavigation).WithMany(p => p.Payments).HasConstraintName("FK_Payments_ReceivedBy");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.PermissionId).HasName("PK__Permissi__EFA6FB2FBAE76139");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<ReportSchedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__ReportSc__9C8A5B49CC57B241");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Report).WithMany(p => p.ReportSchedules)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportSchedules_SavedReports");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1A57913C20");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => e.RolePermissionId).HasName("PK__RolePerm__120F46BA021D3A07");

            entity.Property(e => e.GrantedDate).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Permission).WithMany(p => p.RolePermissions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolePermissions_Permissions");

            entity.HasOne(d => d.Role).WithMany(p => p.RolePermissions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolePermissions_Roles");
        });

        modelBuilder.Entity<SavedReport>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("PK__SavedRep__D5BD4805A2E71130");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.User).WithMany(p => p.SavedReports).HasConstraintName("FK_SavedReports_Users");
        });

        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.HasKey(e => e.SettingId).HasName("PK__SystemSe__54372B1D2E7AA019");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C0DB40AAF");

            entity.HasIndex(e => e.Email, "IX_Users_Email").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.IsActive, "IX_Users_IsActive").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.Username, "IX_Users_Username").HasFilter("([IsDeleted]=(0))");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.UserRoleId).HasName("PK__UserRole__3D978A35C09CFA9A");

            entity.Property(e => e.AssignedDate).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoles)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserRoles_Roles");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoles)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserRoles_Users");
        });

        modelBuilder.Entity<UserSession>(entity =>
        {
            entity.HasKey(e => e.SessionId).HasName("PK__UserSess__C9F492905B7B6FA5");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.User).WithMany(p => p.UserSessions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserSessions_Users");
        });

        modelBuilder.Entity<Vendor>(entity =>
        {
            entity.HasKey(e => e.VendorId).HasName("PK__Vendors__FC8618F3E93C9006");

            entity.HasIndex(e => e.VendorCode, "IX_Vendors_VendorCode").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => e.VendorStatus, "IX_Vendors_VendorStatus").HasFilter("([IsDeleted]=(0))");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.PreferredCurrency).HasDefaultValue("USD");
            entity.Property(e => e.VendorStatus).HasDefaultValue("Active");
        });

        modelBuilder.Entity<VendorContact>(entity =>
        {
            entity.HasKey(e => e.ContactId).HasName("PK__VendorCo__5C66259B7546DAAB");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Vendor).WithMany(p => p.VendorContacts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VendorContacts_Vendors");
        });

        modelBuilder.Entity<VendorDocument>(entity =>
        {
            entity.HasKey(e => e.DocumentId).HasName("PK__VendorDo__1ABEEF0F8F5280B7");

            entity.Property(e => e.UploadedDate).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.UploadedByNavigation).WithMany(p => p.VendorDocuments).HasConstraintName("FK_VendorDocuments_UploadedBy");

            entity.HasOne(d => d.Vendor).WithMany(p => p.VendorDocuments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VendorDocuments_Vendors");
        });

        modelBuilder.Entity<VwActiveJobsSummary>(entity =>
        {
            entity.ToView("vw_ActiveJobsSummary");
        });

        modelBuilder.Entity<VwClientAccountSummary>(entity =>
        {
            entity.ToView("vw_ClientAccountSummary");
        });

        modelBuilder.Entity<VwInvoicesSummary>(entity =>
        {
            entity.ToView("vw_InvoicesSummary");
        });

        modelBuilder.Entity<VwUserActivitySummary>(entity =>
        {
            entity.ToView("vw_UserActivitySummary");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
