using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace ResQNet.DAL.Models
{
    public class ApplicationUser : IdentityUser
    {
        public UserProfile? Profile { get; set; }
    }
}