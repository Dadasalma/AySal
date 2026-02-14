using Microsoft.AspNetCore.Identity;

namespace AySal.Models
{
    public class AdminUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty; // CORRIGÉ
        public DateTime LastLogin { get; set; }
        public bool IsActive { get; set; } = true;
    }
}