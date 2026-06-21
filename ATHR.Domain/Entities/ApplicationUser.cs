using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace ATHR.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string Address { get; set; }

        // Navigation Properties (العلاقات مع الجداول التانية)
        public ICollection<Order> Orders { get; set; }
        public ShoppingCart ShoppingCart { get; set; }
    }
}