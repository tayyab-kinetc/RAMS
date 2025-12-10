using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index("PermissionName", Name = "UQ__Permissi__0FFDA3573FA268B2", IsUnique = true)]
public partial class Permission
{
    [Key]
    public int PermissionId { get; set; }

    [StringLength(100)]
    public string PermissionName { get; set; } = null!;

    [StringLength(500)]
    public string? PermissionDescription { get; set; }

    [StringLength(50)]
    public string Module { get; set; } = null!;

    [StringLength(20)]
    public string PermissionType { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    [InverseProperty("Permission")]
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
