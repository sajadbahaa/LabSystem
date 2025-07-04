using LAB_DataAccess.Entities;
using Microsoft.AspNetCore.Identity;
using System;

namespace LAB_DataAccess.Data
{
    public class ApplicationUser : IdentityUser
    {
        public int? PersonId { get; set; }

        public Persons? Person { get; set; }
    }
}
