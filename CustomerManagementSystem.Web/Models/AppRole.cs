
using Microsoft.AspNet.Identity.EntityFramework;

namespace CustomerManagementSystem.Web.Models
{
    public class AppRole : IdentityRole
    {
        public AppRole() : base() { }
        public AppRole(string name) : base(name) { }
        public string Roles { get; set; }

    }
}