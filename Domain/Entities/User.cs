using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public sealed class User : IdentityUser
    {
        public string FullName { get; set; }
        public Role Role { get; set; }
    }
}

public enum Role
{
    Admin,
    Student,
    Teacher
}


