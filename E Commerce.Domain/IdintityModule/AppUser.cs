using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.IdintityModule
{
    public class AppUser : IdentityUser
    {
        public string Dispalyname = default!;
        public Adress ? adrsess {  get; set; }
    }
}
