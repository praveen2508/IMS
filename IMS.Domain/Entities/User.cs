using IMS.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; } = CommonHelper.GenerateId();
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        [Required]
        public string UserName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public bool IsActive { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public bool IsEmailVerified { get; set; }
        public bool IsPhoneVerified { get; set; }
        public DateTime LastLoginAt { get; set; }   
        public DateTime UpdatedAt { get; set; }
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    }

    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    }

    public class UserRole
    {
        public Guid UserId { get; set; } = CommonHelper.GenerateId();
        public User User { get; set; } = null!;
        public int RoleId { get; set; }
        public Role Role { get; set; } = null!;
        public Guid UserRoleId { get; set; }
        public string AssignedBy { get; set; } = string.Empty;
        public DateTime AssignedAt { get; set; }
        public bool IsActive { get; set; }

    }

    public class Permissions
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

    }

    public class RolePermissions
    {
        public int RolePermissionId { get; set; }
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
        public DateTime AssignedAt { get; set; }

    }

    public class RefreshToken
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Token { get; set; } = string.Empty;
        public bool IsRevoked { get; set; }
        public DateTime ExpiryDate { get; set; }
        public DateTime RevokedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string DeviceInfo { get; set; }
        public string IPAddress { get; set; }

    }

    public class UserSessions
    {
        public Guid SessionId { get; set; }
        public Guid UserId { get; set; }
        public string AccessToken { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime LoginTime { get; set; }
        public DateTime LogoutTime { get; set; }
        public bool IsActive { get; set; }
        public string DeviceInfo { get; set; }
        public string IPAddress { get; set; }
        public string Location { get; set; }
        public string Browser { get; set; }


    }

    public class LoginHistory
    {
        public int LoginHistoryId { get; set; }
        public Guid UserId { get; set; }
        public DateTime LoginAt { get; set; }
        public bool LoginStatus { get; set; }
        public string DeviceInfo { get; set; }
        public string IPAddress { get; set; }
        public string FaliureReason { get; set; }
        public string Browser { get; set; }


    }

    public class OTPVerification
    {
        public int OTPId { get; set; }
        public Guid UserId { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsUsed { get; set; }
        public string OTPCode { get; set; }
        public string Purpose { get; set; }
        public DateTime GeneratedAt { get; set; }
        public DateTime VerifiedAt { get; set; }


    }

    public class EmailVerification
    {
        public int VerificationId { get; set; }
        public Guid UserId { get; set; }
        public string VerificationToken { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsVerified { get; set; }
        public DateTime SentAt { get; set; }
        public DateTime VerifiedAt { get; set; }


    }

    public class PasswordResetTokens
    {
        public Guid ResetTokenId { get; set; }
        public Guid UserId { get; set; }
        public string ResetToken { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsUsed { get; set; }
        public DateTime RequestedAt { get; set; }
        public DateTime UsedAt { get; set; }


    }

    public class AuditLogs
    {
        public int AuditLogId { get; set; }
        public Guid UserId { get; set; }
        public string Action { get; set; }
        public string EntityName { get; set; }
        public string EntityId { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string IPAddress { get; set; }
        public string Remarks { get; set; }
        public DateTime PerformedAt { get; set; }


    }
}
