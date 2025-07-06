using Microsoft.AspNetCore.Identity;
using System;

namespace LAB_DataAccess.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public int? PersonId { get; set; }
        // i add column column PrivateUserId to ApplicationUser
        public People? Person { get; set; }

        public ICollection<OrdersAnalacyces>? ordersAnalacyce { get; set; }
        public ICollection<DaliyNotes>? daliyNotes { get; set; }
    }
}
